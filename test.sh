#!/bin/bash
exepath="$(dirname $BASH_SOURCE)/test/bin/Debug/net8.0/test"

output=""
if [ -n "$1" ]; then
    if [ "$1" = "dump" ]; then
        if [ -n "$2" ]; then
            output="$2.dump.txt"
        fi
    fi
fi

if [ -n "$output" ]; then
    "$exepath" "$@" >"$output"
else
    "$exepath" "$@"
fi