# Contributing

Run `build.cmd` on Windows before submitting a change. The test suite runs without hardware. Include a regression test for any framing or validation change.

For a new panel, open a compatibility issue first. Include the model, dimensions, firmware version, USB VID/PID and operating system. Omit serial numbers, account names and machine paths. Use synthetic replies for fixtures. Keep device matching strict and add a rejection test for a near match.

Separate transport changes from rendering changes. For hardware runs, report the target frame rate, elapsed time, successful writes, observed disconnects and whether the image remained visible after reconnecting.

Only submit code you have permission to distribute under the MIT license. Do not include vendor packages, proprietary assets, firmware dumps or live capture files.
