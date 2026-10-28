/* TEST ONLY: new source, never original GS. Reads this calling thread's MXCSR.
   No setters, memory/network/process inspection, constructors or game code. */
#include <xmmintrin.h>
#if defined(_WIN32)
__declspec(dllexport)
#endif
unsigned int gs_ai_test_read_mxcsr(void) { return _mm_getcsr(); }
