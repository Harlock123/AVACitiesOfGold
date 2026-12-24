<!-- The start of every tagged release's notes (build.yml prepends it to GitHub's generated changelog). -->
## Install

One download per system, with everything inside (no .NET to install).

- **Windows** (`win-x64`, `win-arm64`, `win-x86`): unzip and run `AVACitiesOfGold.exe`.
- **macOS** (`osx-arm64` for Apple silicon, `osx-x64` for Intel): untar and open `AVACitiesOfGold.app` (drag it to Applications if you like). It isn't signed with an Apple developer ID, so the first time macOS won't open it ("Apple could not verify AVACitiesOfGold is free of malware"): choose **Done**, then open **System Settings › Privacy & Security**, scroll down to the note about AVACitiesOfGold and click **Open Anyway** (and **Open Anyway** again, with your password). After that it opens like any other app. If macOS says instead that it "is damaged and can't be opened", it isn't: in Terminal, in the folder the app is in, clear the download mark once, then open it:
  ```bash
  xattr -dr com.apple.quarantine AVACitiesOfGold.app
  ```
- **Linux** (`linux-x64`, `linux-arm64`, `linux-arm`): untar and run `./AVACitiesOfGold`. To put it in the app launcher with its icon, run `./AVACitiesOfGold install-desktop` once.
