# D215 live display protocol

These observations apply to the D215 9.16-inch horizontal panel running firmware 3.2. USB IDs alone do not identify a compatible device.

1. Find the COM interface for `33C3:7792`, interface 00. Open the serial port at 2,000,000 baud, 8N1.
2. Query device information. Check the response length, checksum, command, model, resolution, angle and firmware before streaming.
3. Start live mode. Repeat the live command every 1.5 seconds during the run. Serialize commands and frames on one thread.
4. Send a complete JPEG per frame. A successful write only confirms that the host accepted the data.
5. On a normal stop, send the stream end marker and release the port. There is no reboot request.

| Packet | Bytes |
| --- | --- |
| Device query | `55 AA 07 00 06 0C 01` |
| Live mode | `55 AA 07 00 11 17 01` |
| Info response | `55 AA`, total length (u16), `06`, UTF-8 JSON, checksum (u16) |
| Frame | JPEG length (u32), JPEG data, checksum (u16) |
| End marker | `FF D9 FF D9` |

Integers are little-endian. Sum all bytes before the checksum and keep the low 16 bits. The application limits JPEGs to 50,000 bytes as a local test setting.

## Test method

Close the vendor application. Keep the same cable, port and image. Start with 2 FPS, then repeat at 10 and 20 FPS. Record USB disappearance separately from write failures. Repeat runs before drawing conclusions. A single stable run cannot isolate power, firmware, rendering or sensor polling.

The original prototype sent 1,773 frames in 900 seconds at the 2 FPS setting. On that unit, Windows observed two brief USB disconnects roughly 8 and 16 seconds after the sender exited. The cause is unknown. Check post-exit behavior separately.

## Source layout

- `D215.cs` validates hardware replies and creates packets.
- `PanelPort.cs` handles Windows discovery and serial communication.
- `TestCard.cs` renders and rotates the JPEG once per connection.
- `Program.cs` owns the send loop, logging and bounded recovery.
- `tests/ProtocolTests.cs` uses synthetic device replies and independent frame checks.
