set(RESCOMP_CSPROJ_PATH "${CMAKE_CURRENT_LIST_DIR}/../src/Data2C/Data2C.csproj")

# We add this as a dependency so that if the compiler binary changes we rebuild all resources too
set(RESCOMP_DLL_PATH "${CMAKE_CURRENT_LIST_DIR}/../src/Data2C/bin/Debug/net10.0/Data2C.dll")

add_custom_target(resource_compiler
    COMMENT "Building Data2C"
    COMMAND dotnet build "${RESCOMP_CSPROJ_PATH}" "--nologo" "--tl:off"
    BYPRODUCTS "${RESCOMP_DLL_PATH}"
    VERBATIM
)

function(data2c_compile _target _stage _inFile)
    cmake_path(REMOVE_EXTENSION _inFile OUTPUT_VARIABLE _inStem)
    string(REGEX REPLACE "[\/\\]" "__" _pathHash ${_inStem})

    file(REAL_PATH ${_inFile} _fullPath BASE_DIRECTORY ${CMAKE_CURRENT_SOURCE_DIR})

    set(_srcFile "${CMAKE_CURRENT_BINARY_DIR}/rescomp/data/${_inStem}.c")
    set(_hdrFile "${CMAKE_CURRENT_BINARY_DIR}/rescomp/data/${_inStem}.h")

    target_sources(${_target} PRIVATE ${_srcFile})

    add_custom_command(
        COMMENT "Compiling ${_stage} resource ${_fullPath}"
        MAIN_DEPENDENCY "${_fullPath}"
        DEPENDS resource_compiler ${RESCOMP_DLL_PATH}
        OUTPUT ${_srcFile} ${_hdrFile}
        COMMAND dotnet run "--no-build" "--project" "${RESCOMP_CSPROJ_PATH}" "--" ${_stage} "${_fullPath}" "${_srcFile}" "${_hdrFile}" "${_pathHash}"
        WORKING_DIRECTORY ${CMAKE_CURRENT_BINARY_DIR}
        VERBATIM
        CODEGEN
    )
endfunction()
