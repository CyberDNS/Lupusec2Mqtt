#!/usr/bin/env bash
# Prints the version of a dev build (a push to master), e.g. 4.2.1-dev.20261129153012:
# the patch after the newest release tag (v4.2.0 → 4.2.1), then the commit's
# time (UTC, to the second). Needs the tags in the checkout (fetch-depth: 0).
#
# Used by docker-publish.yml (image tag, app version) and sync-hassio-addons.yml
# (add-on version), so both name the same build. The number only grows from
# commit to commit, so Home Assistant offers every new dev build as an update.
set -euo pipefail
cd "$(dirname "$0")/.."
latest=$(git tag --list 'v[0-9]*.[0-9]*.[0-9]*' --sort=-v:refname | head -1)
latest=${latest:-v0.0.0}
IFS=. read -r major minor patch <<< "${latest#v}"
stamp=$(TZ=UTC git log -1 --format=%cd --date=format-local:%Y%m%d%H%M%S "${1:-HEAD}")
echo "${major}.${minor}.$((${patch%%[!0-9]*} + 1))-dev.${stamp}"
