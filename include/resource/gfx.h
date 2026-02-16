#pragma once

/*
 * This header defines the C structure used by the gfx compiler.
 * A gfx is a single planar array of RGBA pixels.
 */

#ifdef __cplusplus

#include <cstdint>

extern "C" {
    
#else

#include <stdint.h>
    
#endif
    
typedef struct gfx_s
{
    uint16_t width;
    uint16_t height;
    const uint32_t* pixelData;
} gfx_t;
    
#ifdef __cplusplus
}
#endif
