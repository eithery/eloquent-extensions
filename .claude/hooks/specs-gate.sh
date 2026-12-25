#!/bin/bash
# Stop hook: blocks the stop (exit 2) while the specs fail.

# Already continuing because of this hook: don't loop.
if grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# Nothing to check without changed or untracked C# sources, projects or global.json.
if [ -z "$(git status --porcelain --untracked-files=all -- '*.cs' '*.csproj' global.json)" ]; then
    exit 0
fi

if output=$(DOTNET_CLI_UI_LANGUAGE=en dotnet test --solution eloquent_extensions.slnx --no-ansi --no-progress 2>&1); then
    exit 0
fi

{
    echo "Specs are not green (dotnet test --solution eloquent_extensions.slnx)."

    # Failing spec names, each with the first line of its error message.
    echo "$output" | awk '
        /^failed .* \([^()]*\)$/ { sub(/ \([^()]*\)$/, ""); print "  " $0; message = 1; next }
        message && !/^  from / { print "  " $0; message = 0 }'

    # Build errors and the reason for the exit code.
    echo "$output" | grep -E ': error |^Test run completed with' | sort -u | head -n 20

    # Anything else, such as a missing SDK or an aborted test run.
    if ! echo "$output" | grep -Eq '^failed |: error '; then
        echo "$output" | tail -n 10
    fi
} >&2
exit 2
