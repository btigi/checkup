## Introduction

Checkup is a console application to check the status of websites.

## Download

Compiled downloads are not available.

## Compiling

To clone and run this application, you'll need [Git](https://git-scm.com) and [.NET](https://dotnet.microsoft.com/) installed on your computer. From your command line:

```
# Clone this repository
$ git clone https://github.com/btigi/checkup

# Go into the repository
$ cd src

# Build  the app
$ dotnet build
```

## Configuration

Checks are defined in `checks.json`, read from the application folder.


```json
[
  { "name": "My Site", "url": "https://example.com", "type": "ping" },
  {
    "name": "My Blog",
    "url": "https://blog.example.com",
    "type": "content",
    "expectedContent": "Welcome"
  }
]
```

`type` can be defined as:
- **ping** — Resolves the URL host and sends an ICMP ping
- **content** — HTTP GET of the URL; success = status is success (2xx) **and** the response body contains `expectedContent` (case-insensitive).

## Notes

No action is taken if an uptime check fails (other than to record the fact in the database).


## Licencing

bimorg is licenced under the MIT licence - full licence details are available in licence.md