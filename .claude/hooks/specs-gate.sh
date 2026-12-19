#!/bin/bash
# Stop hook: blocks the stop (exit 2) while the specs fail.

# Already continuing because of this hook: don't loop.
if grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# Nothing to check without changed or untracked C# sources or projects.
if [ -z "$(git status --porcelain --untracked-files=all -- '*.cs' '*.csproj')" ]; then
    exit 0
fi

if output=$(DOTNET_CLI_UI_LANGUAGE=en dotnet test eloquent_extensions.sln 2>&1); then
    exit 0
fi

{
    echo "Specs are not green (dotnet test eloquent_extensions.sln)."

    # Failing spec names, each with the first line of its error message.
    echo "$output" | awk '
        /^  Failed / { sub(/ \[[^]]*\]$/, ""); print; next }
        /^  Error Message:/ { getline; print "   " $0 }'

    # Build errors and the totals line.
    echo "$output" | grep -E ': error |^Failed!' | sort -u | head -n 20

    # Anything else, such as a missing SDK or an aborted test run.
    if ! echo "$output" | grep -Eq '^  Failed |: error '; then
        echo "$output" | tail -n 10
    fi
} >&2
exit 2
