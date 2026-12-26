[![.NET](https://github.com/CyberDNS/Lupusec2Mqtt/actions/workflows/dotnet.yml/badge.svg)](https://github.com/CyberDNS/Lupusec2Mqtt/actions/workflows/dotnet.yml)
![Code quality](https://github.com/CyberDNS/Lupusec2Mqtt/actions/workflows/codeql.yml/badge.svg)

# Lupusec2Mqtt

Make your Lupusec XT2 (and compatible) Alarm System available on an MQTT Broker (compatible with Home Assistant).

### Tested with
- XT1 Plus
- XT2
- XT2 Plus

### What is already working

- Alarm panel (config, state, set)
- Burglar Alarm state (config, state)
- Open/Close contacts (config, state)
- Movement detector (config, state)
- Power switch (config, state, set, power, energy)
- Lock (config, state, set)
- Temperature/Humidity sensor (config, state)
- Smoke detector (config, state)
- CO detector (config, state; the alarm state is not yet confirmed on real hardware)
- Water detector (config, state)
- Vibration detector (config, state)
- Cover (config, state, position, set, set position)
- Thermostat (config, state, set mode (off, manual mode (heat), auto), set temperature)

If a value (for example a thermostat's mode or setpoint, or a sensor's temperature) is missing from the panel's response or cannot be parsed, Lupusec2Mqtt does not publish a placeholder. The last value stays in place, including the retained message on the broker, and a warning is logged once.

### Diagnostics

The root URL of Lupusec2Mqtt's web endpoint (`http://<host>:<port>/`) returns a zip file (`diagnostics.zip`) with the panel's responses. Besides the parsed lists, it contains the raw responses of `/action/deviceListGet` and `/action/deviceGet` (`deviceListGet.raw.json`, `deviceGet.raw.json`) with every field the panel returns. Please attach this zip when you open an issue about a device that is not shown correctly (remove names you do not want to share).

## Installation

## Home Assistant Addon

It is available as Addon that can be directly installed by the Supervisor tab.  
The repository is: https://github.com/CyberDNS/hassio-addons-repository

## Manual Docker Configuration

### Alternative 1: Environment variables
For users who want to run Lupusec2Mqtt as a standalone Docker container (not as a Home Assistant addon), you can use the following `docker run` command as an example for the amd64 architecture:
```bash
docker run -e "Mqtt__Server=127.0.0.1" -e "Mqtt__Login=" -e "Mqtt__Password=" -e "Lupusec__Url=http://192.168.2.50" -e "Lupusec__Login=admin" -e "Lupusec__Password=lupusecpassword" -e "MotionSensor__DetectionDuration=120" -e "Serilog__MinimumLevel__Default=Information" ghcr.io/cyberdns/lupusec2mqtt:latest
```
The image is multi-arch (amd64, arm64, arm/v7), so Docker pulls the right variant automatically. Available tags:
```
ghcr.io/cyberdns/lupusec2mqtt:dev      # latest master branch (dev channel)
ghcr.io/cyberdns/lupusec2mqtt:edge     # latest tagged version (edge channel)
ghcr.io/cyberdns/lupusec2mqtt:latest   # last version promoted to prod
ghcr.io/cyberdns/lupusec2mqtt:<tag>    # pinned to a specific release tag
```

### Alternative 2: Volumes
An alternative approach is to use Docker volumes. The settings are located in the container at `/data/options.json`. The file should look like this:
```json
{
"Mqtt:Server": "127.0.0.1",
"Mqtt:Login": "",
"Mqtt:Password": "",
"Lupusec:Url": "http://192.168.2.50",
"Lupusec:Login": "admin",
"Lupusec:Password": "lupusecpassword",
"Serilog:MinimumLevel:Default": "Information",
"MotionSensor:DetectionDuration": 120,
"PollFrequencyInSeconds": 2
}
```


