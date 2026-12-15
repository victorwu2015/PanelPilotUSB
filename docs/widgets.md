# Widget candidates / 候选组件

Planning only. None of these widgets is enabled in the diagnostic build. The numbers are stable selection IDs.

| ID | Component | Data |
| --- | --- | --- |
| 01 | CPU | Load, clock, temperature and package power |
| 02 | GPU | Load, temperature, VRAM and power |
| 03 | Memory | Used, total and available RAM |
| 04 | Storage | Free space, read/write rate and SSD temperature |
| 05 | Network | Upload, download and optional latency |
| 06 | Cooling | Fan and pump RPM |
| 07 | Game performance | FPS, frame time and 1% low |
| 08 | AI workload | GPU memory, inference rate and local job progress |
| 09 | Clock | Local time, world clocks, date and weekday |
| 10 | Weather | Current conditions, forecast and air quality |
| 11 | Agenda | Next event, countdown and focus timer |
| 12 | Media | Track, artist, artwork and progress |
| 13 | Audio | VU meters, spectrum and mute state |
| 14 | Artwork | Local image, slideshow or animation |
| 15 | Diagnostics | USB status, send rate, last disconnect and uptime |
| 16 | Alerts | Temperature, disk space and connection thresholds |
| 17 | Smart home | Optional Home Assistant entities |
| 18 | Custom data | Local JSON, HTTP or MQTT values |

Use text, bars, gauges or sparklines as views over shared data. Collect each metric once, refresh independently of the USB sender, and mark missing or stale readings. Keep network and account integrations opt-in.
