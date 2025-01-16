# Code golf versus production code

Code golf and production engineering optimize different objectives.

| Code golf may reward | Production code usually rewards |
|---|---|
| fewer source bytes | clear intent and maintainability |
| reused short variables | meaningful names and narrow state |
| implicit assumptions | explicit validation and contracts |
| dense expressions | debuggable steps |
| environment-specific behavior | portability and stable interfaces |
| unusual data encodings | conventional representations |

Studying golf can improve knowledge of a language, algorithms, and alternative representations. Copying golfed code into production without restoring clarity and robustness usually makes the software worse.

Treat each entry as an experiment in constrained source representation, not as a general style recommendation.

