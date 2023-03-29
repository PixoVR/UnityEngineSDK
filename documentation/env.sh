#!/bin/bash

export PROJECT_NAME='UnityEngineSDK'					# should be short enough to fit on the documentation page
export PROJECT_VERSION=`cd ../; git tag | tail -n 1`			# the last tagged version
export PROJECT_BRIEF='Documentation for the Unity C# Library'		# a brief description of the SDK or module
export PROJECT_STATUS='active'
export PROJECT_LOGO='docs-doxygen/doxygen-custom/defaultIcon.png'	# an icon for the submodule, or 'docs-doxygen/doxygen-custom/defaultIcon.png'.  Path is relative to the folder containing `build.sh`.
export PROJECT_REPO='https://github.com/PixoVR/UnityEngineSDK'		# the project repo url, for cloning
export PROJECT_URL='/UnrealEngineSDK'					# subfolder used for documentation: 'https://docs.pixovr.com/SomeSDK-Target', like 'ApexSDK-Unreal'
export DEV_PROJECT_URL='../../../../Unity/UnityEngineSDK/documentation/html/index.html'	# a url for local development, which is used when `docs-root` is publishing on a local system via `DEV=true ./build.sh`.  This will usually just be to replace `SomeSDK-Target` with the repo name.
export PROJECT_MAIN_PAGE='../pages/mainpage.md'				# the main home markdown page for the documentation

export DOXYGEN_FILTER='scripts/unity_filter.py'				# a script filter for interpreting the code (adds stuff like decorators or macros)
#export DOXYGEN_INPUT='"../../"'						# a list of input folders for documenting, which is a whitespace-separated list of (optionally) quoted paths.  The Doxyfile will already include "../pages" for you.  Paths are relative to the `docs-doxygen` folder.
export DOXYGEN_INPUT='"../../com.pixovr.audiounitysdk"
"../../com.pixovr.coreunitysdk"
"../../com.pixovr.eventunitysdk"
"../../com.pixovr.fadeunitysdk"
"../../com.pixovr.lobbyunitysdk"
"../../com.pixovr.loginunitysdk"
"../../com.pixovr.netunitysdk"
"../../com.pixovr.quizunitysdk"
"../../com.pixovr.vrInputunitysdk"'
#export DOXYGEN_EXCLUDE='"../../readme.md"\n"../../PluginDev"\n"../../documentation"\n"../../Pico\ Unity\ Integration\ SDK-2.0.5"'	# a list of paths to exclude when building.
export DOXYGEN_EXCLUDE=''
export DOXYGEN_STRIP_FROM_PATH="$( cd "$( dirname "${BASH_SOURCE[0]}" )/../" && pwd)"	# the full absolute path to the root folder to be removed during publish.  This is kind of cosmetic but helps reduce confusion when finding libraries.
export DOXYGEN_IGNORE_PREFIX=''						# a class/method/variable prefix to be ignored when alphabetizing.  For instance if everything is pApexSDK, mMatrix, etc, the ignore prefix may want to be "p m" where the list is a whitespace-separated list of prefixes.  The ignore order matters, where longer entries should be first.

# user variables.  Useful when writing pages that refer to other urls, but don't want to hardcode them in.  For instance, use `$(APEX_SERVER_URL)` in a markdown page to resolve the variable reference.
#export APEX_SERVER_URL='https://apex.pixovr.com'
