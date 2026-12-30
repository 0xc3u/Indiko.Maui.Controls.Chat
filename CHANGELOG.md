## [1.8.1](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.8.0...v1.8.1) (2026-12-11)

### Bug Fixes

* **ios:** wrap long system messages, fit cells to the chat width, draw initials avatar ([067292d](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/067292d7c6369482db25e7629011d9c0d9cf1054))


# [1.8.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.7.0...v1.8.0) (2026-08-15)


### Features

* add Windows (WinUI 3) platform support for ChatView ([4bfb173](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/4bfb17308c9da83438da7fac71446227dad486cf))

# [1.7.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.6.0...v1.7.0) (2026-06-30)


### Features

* add link-preview (URL unfurl) cards for text messages ([2cdc0ca](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/2cdc0ca04a70934c42cd3b2326ef4400947da491))
* add optional ChatInputView composer ([f2d308d](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/f2d308d223cf4851b79fa3dd3607d777be849fa4))
* attachment sheet (photo/video/camera) in ChatInputView + composer backlog ([449d463](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/449d4634a3af02f8ce94206ac35ae098f8cd64b6))
* edit-message mode in ChatInputView ([82e9bfa](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/82e9bfa5791b65f1932d16981442e38282c7b629))
* WhatsApp-style voice recording in ChatInputView ([6251efc](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/6251efc3928a0c42add13781c020a5b9c6913a8e))

# [1.6.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.5.0...v1.6.0) (2026-06-27)


### Features

* add styleable scroll-to-bottom button with unread badge ([82d99ca](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/82d99ca603bbba7defc7ceb22ea4c78e2db77f96))
* add swipe-to-reply gesture (iOS + Android) ([cf4a112](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/cf4a1125f44599fe69be3fc655d407afdb11f698))
* tap reply preview to jump to the original message ([a2bb6a9](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/a2bb6a94364aa26e31537bebd57eb6b4c36ec709))

# [1.5.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.4.0...v1.5.0) (2026-06-27)


### Features

* clickable links / data detectors in text messages ([d16abc2](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/d16abc2ae33eee87e5175fdd48b52822ef754992))
* media captions for image and video messages ([5be02be](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/5be02becb70828b6b6829149ae29cf1f8875f4a9))
* sender name with consecutive-message grouping ([a99cd80](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/a99cd8040a543ac78566f131257d3ec40229e010))

# [1.4.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.3.0...v1.4.0) (2026-06-26)


### Bug Fixes

* enable long-press react on the Android video poster overlay ([8f693fd](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/8f693fd8d4632c89d08b6353572478074fedd2ac))


### Features

* full-screen image viewer with pinch-to-zoom ([c7b2d95](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/c7b2d951e4d39b0cbe48ade541b31eb24967378e))
* play videos full screen by default (opt-out OpenVideoFullScreen) ([f6dc563](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/f6dc5633eb7bc6f0ffce06d8e7d941d6609e0478))
* tap-to-play video with blurred poster instead of auto-play ([aa8ef0a](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/aa8ef0a2189e635af251214e0554a4a5ea2e9b23))
* video play/pause + seek controls (Android MediaController) ([72d95d0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/72d95d0f565b9d79a726b06394fec9f4f265fcd5))

# [1.3.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.2.2...v1.3.0) (2026-06-26)


### Bug Fixes

* size iOS image message bubbles to the image instead of raw pixels ([2e18607](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/2e1860725d02974b4f3d820e694e36556bd52e9e))


### Features

* real voice-note cells with Android audio parity ([220afda](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/220afda6f566c8f0ea2871e0a7bd34724cbdee7b))

## [1.2.2](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.2.1...v1.2.2) (2026-06-26)


### Bug Fixes

* correct iOS inverted-list scroll position and load-more handling ([8b1a662](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/8b1a6620dc214821ba9eea90481e58e05a421111))

## [1.2.1](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.2.0...v1.2.1) (2026-06-26)


### Bug Fixes

* resolve iOS build errors in ChatViewHandler ([8710e76](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/8710e76cb2d5cd5489e54d380ed11798319bf388))
* resolve merge conflicts using working-tree changes ([6aaaaf5](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/6aaaaf53b93168c07ea343d370bb42031f2e8739))

# [1.2.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.1.5...v1.2.0) (2026-03-31)


### Features

* Upgrade to .NET 10 and implement inverted ChatView on iOS ([3b8dd4a](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/3b8dd4a3cef15d4cb934eb54a009ced1d709c38b))

## [1.1.5](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.1.4...v1.1.5) (2025-10-25)


### Bug Fixes

* Fixes chat message appending and scrolling ([239c848](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/239c848df9a746d153729599869e051757d05e9e))

## [1.1.4](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.1.3...v1.1.4) (2025-10-24)


### Bug Fixes

* Improves iOS ChatView performance and stability ([2778867](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/27788678f201929fdd8d8297e8d3c28d089c7b00))

## [1.1.3](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.1.2...v1.1.3) (2025-10-23)


### Bug Fixes

* Updates font size properties to double ([d926736](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/d926736f9bbba321ee7f4679c4f1bb0d14b49176))

## [1.1.2](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.1.1...v1.1.2) (2025-05-26)


### Bug Fixes

* **android:** position context menu using anchor view ([2af82da](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/2af82da8be2c1c4506392c416edd50a48bb6198c))
* Updates repository and project URLs ([de39af2](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/de39af2081793c4bde51d877579dd812e6899812))

## [1.1.1](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.1.0...v1.1.1) (2025-03-03)


### Bug Fixes

* update nuget package description ([e500b16](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/e500b1605a8761e316f8928a3a82d7767c23c9d8))

# [1.1.0](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/compare/v1.0.0...v1.1.0) (2025-03-03)


### Bug Fixes

* updated ([1cdbc5e](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/1cdbc5e251048955e6f99acff5c24f0bf3e5a069))


### Features

* added context menu on longpress ([4234415](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/423441503692cb5aeab4a4fb3e2a36b81b250117))
* added long press support ([e176ec4](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/e176ec4cbcc62103e40dd38d7a6dcf17c0b7ea6e))
* Added long press support ([0782d0e](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/0782d0e9230d6e66cfd58c82f760655d2266a90d))

# 1.0.0 (2025-02-28)


### Bug Fixes

* android layout issues ([70e187d](https://github.com/0xc3u/Indiko.Maui.Controls.Chat/commit/70e187d0bf2d9d62dbe634fb46f15a3a87a73ca9))
