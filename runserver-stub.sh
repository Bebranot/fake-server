#!/usr/bin/env bash
set -euo pipefail
dotnet run --project Content.Server -- --config-file Resources/server_config.toml
