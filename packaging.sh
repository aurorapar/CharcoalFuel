#!/usr/bin/env bash

echo "Please enter version number: "
read version

package_file="$PWD/$(basename $PWD)-$version.zip"

if test -f $package_file; then
    rm $package_file
fi

zip -j $package_file ./bin/Debug/Mods/mod/*
pushd ./bin/Debug/Mods/mod
zip -r $package_file assets/*
popd

