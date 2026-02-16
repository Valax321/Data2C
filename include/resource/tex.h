#pragma once

/*
 * This header defines the C structure used by the tex compiler.
 * A tex is like a gfx but has multiple mip levels.
 */

#ifdef __cplusplus

#include <cstdint>

extern "C" {
    
#else

#include <stdint.h>
    
#endif
    
    typedef struct tex_s
    {
        uint16_t width;
        uint16_t height;
        const uint32_t* const* mipData;
        uint32_t mipCount;
    } tex_t;
    
#ifdef __cplusplus
}
#endif
