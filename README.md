# Ctrlctrl

A program to allow Android/iOS phones (or anything can be connected to the local network) to be used as real controllers!

Since a Xbox 360 Controller can cost about ~50 USD, playing a couch game with 4 people can cost ~200 USD.
There are cheap alternative controllers out there, but it's not a 1:1 replica of the button inputs, requiring a program to translate it back to Xbox 360 inputs.

For quick sessions or for students, spending money on a controller and then rarely using it is simply not a viable option.

So, it's over? Back to browser couch games where 2-3 players sharing the same keyboard cramming together?

But wait, there's a loophole, **phones**. In the big 2026(7) _676767_, everybody got a phone. So how about we put the buttons onto the screen?

Boom, ~xPalm~ Ctrlctrl was born as a middle-man between devices and **viGEm** to have real controllers on PC.

# Features

- **Plug-and-play**: Hosts will show up on clients in the same network via multicast discovery.
- **Simple protocol**: Make your own custom controller interface with literally anything. (ESP32, Pico W, another computer,...)
- **Profile-based** (phone clients only, duh): Customize the client's buttons, joysticks positions, behavior; auto switch based on current active game.
- **Community API**: Post your, save other profile layouts to not have to setup from scratch for every game!

# Technical

Before any UI shows up on screen, the program deploy 6 services that cover the whole execution lifecycle, each serves its own distinct purpose.

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" width="680" height="790" alt="services-dark" srcset="https://github.com/user-attachments/assets/62baa6c2-e3c5-44ed-85b6-0986b1051d02" />
    <source media="(prefers-color-scheme: light)" width="680" height="790" alt="services-light" srcset="https://github.com/user-attachments/assets/6f4e9536-93e5-4d0b-af5e-0098e09e6076">
    <img alt="services-light" src="https://github.com/user-attachments/assets/98f04213-c99c-4ac5-b89c-99aca2cfcc3f">
  </picture>
  <br>
  <i><sup>Fig 01. Services flow overview</sup></i>
</p>

## 1. `LocalIpService`

Despite the misleading name, this service will detect for any network change and lookup the local IP address when that happens.

When Windows notifies a network change, it will attempt to contact `1.1.1.1` (Cloudflare). The OS will selects a network interface for routing the connection,
will would most likely be the interface that stores the local IP address of this machine on LAN.

For when there's no internet connection on that LAN. The program will enumerate and pick an IP address that has a gateway.

After a local IP was chosen, unless it's the same IP address as before, it will send a `LocalIpMessage` with the new IP for other services to consume,
also changes the `LocalEndpoint` property for UI to change.

## 2. `WindowEventService`

A notifier hooked from Windows API to notify any window events. The service is interested in the focus event of a window, it can signal that
the user has opened a game and it's active.

It will send a `WindowMessage` with the window data from the event for further processing.

## 3. `BeaconService`

**Listens to `ServiceRestartMessage` & `LocalIpMessage` to recover/rebuild itself.**

The discovery service! It will join `224.3.29.115:45783` multicast group and starts pinging in that group.

| Direction | Payload | Description |
|---|---|---|
| Server → Multicast | `len`, `port[2]:uint16`, `name[len]` | `len` is the bytes length of host's `name` |

It will ping in a 1 second interval, pinging can be enabled/disabled by the user.

## 4. `TcpGatewayService`

**Listens to `ServiceRestartMessage` & `LocalIpMessage` to recover/rebuild itself.**

From this point on of the handshake & connection, every message starts with a 1-byte flag.

The entry point for clients. The job for this service is to accept any incoming connection, and read introduction given by client:

| Direction | Flag | Payload | Description |
|---|---|---|---|
| Client → Server | `7` | `len`, `deviceId[16]`, `name[len]` | - `len` is the bytes length of client's `name` <br> - `deviceId` is the UUID of the client |

If the introduction is sent correctly, the service hands the connection and information it off to `ClientHandler`, which will run the whole logic of the connection.

### 4.1. `ClientHandler`

The class will generate a 4 digits PIN code and the controller handler upon initialization.
At this stage, the UI will display the newly connected client for user to manage. The handler will then spin up a task to handle the connection.

### 4.1.1. Handshake

| Direction | Flag | Payload | Description |
|---|---|---|---|
| Client → Server | `1` | `code[4]` | Auth request with a 4-byte pairing code |
| Server → Client | `1` | none | Accepted, the virtual Xbox 360 controller is connected |
| Server → Client | `0` | none | Rejected, the server closes the connection |

### 4.1.2. Client → Server (after accept)

| Flag | Payload | Description |
|---|---|---|
| `2` | `id`, `state` | Button. `state`: `1` = pressed, otherwise released |
| `3` | `id`, `value` | Slider (trigger), `value` is 0 - 255 |
| `4` | `stick`, `x[2]:int16`, `y[2]:int16` | Joystick. `stick`: `0` = left, `1` = right |
| `5` | none | Ping |

`id` is the ViGEm Xbox 360 button or slider identifier.

### 4.1.3. Server → Client

| Flag | Payload | Description |
|---|---|---|
| `5` | none | Pong (reply to ping) |
| `2` | `intensity` (1 B) | Vibration, `(largeMotor * 2 + smallMotor) / 3` |
| `0` | none | Disconnect (sent best-effort on close) |

## 5. `ClientsCentral`

**Listens to `ServiceRestartMessage` to recover/rebuild itself.**

`ClientsCentral` tracks connected clients (keyed by `IPEndPoint`) and continuously polls them to report controller state. Also exposes an observable list for the UI.

Controller submit polling requires high timer resolution and compute intensive if the polling rate is high, which is why this service is the only service that uses
`Thread` with highest priority instead of the conventional `Task.Run`. In the thread, it changes the timer resolution to be the same as the polling rate in `ms`.

The service holds a full collection of all clients. But when client fails inside of itself, like disconnections, the service can't actively search for it, which is why
the service listens for `ClientSelfBanishMessage`, the message happens any time the client trying to remove itself from the collection from any unrecoverable errors.

## 6. `UdpJoystickService`

**Listens to `ServiceRestartMessage` & `LocalIpMessage` to recover/rebuild itself.**

This service only listens for joysticks event on UDP, and call into `ClientHandler` via `ClientsCentral` to set the joysticks state.

| Direction | Flag | Payload | Description |
|---|---|---|---|
| Client → Server | `4` | `stick`, `x[2]:int16`, `y[2]:int16` | Joystick. `stick`: `0` = left, `1` = right |

Since on mobile, moving the joystick will rapidly sends data that overwrites the previous state, it's not a good idea to use TCP.
The TCP connection supports this message flag because it can serve purposes, like a static button guided as joystick input.

# LLM Disclosure

LLM usage is heavily controlled in this project, we carefully read through the generated code before implementing into our project. We never gave it the full context of the project,
only small pieces, just enough to guide/fix our issues.

- Generate examples of dependencies usage when there's no/clear documentation available.
- Make boilerplate code, repeated code setup; allowing us to have more mental thinking room about the project itself.
- Guide through MVVM/XAML quirks, fixing binding issues.

Apart from these stated usage, everything else is thought out and implemented by us (services, protocol, logic, UI, flow,...)!

# Credits & Attributions

## Technologies

- [viGEm](https://github.com/nefarius/vigembus): Virtual controller emulation, the soul of this project.
- [WinEventHook](https://github.com/OpenByteDev/WinEventHook): Active window hook.
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet): .NET MVVM library with helpers.
- [QRCoder](https://github.com/Shane32/QRCoder): QR code generation.

## Frontend

- [WPF UI](https://wpfui.lepo.co/): Fluent UI components library.
- [SmoothScrollBehavior](https://github.com/maihcx/wpfui/tree/%231546): Smooth scrolling PR for WPF UI, integrated in `Helpers`.
- [Kenney](https://kenney.nl/): Xbox Series input icons.

## License

Ctrlctrl's source code and the software itself are released under AGPL-3.0 license. See [LICENSE.txt](https://github.com/kemolumi/ctrlctrl/blob/master/LICENSE.txt).
