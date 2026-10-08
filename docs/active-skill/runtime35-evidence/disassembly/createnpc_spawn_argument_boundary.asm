
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e39919 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2e095>:
  e39919:	8b 5d a8             	mov    ebx,DWORD PTR [rbp-0x58]
  e3991c:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  e3991f:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  e39922:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  e39925:	41 b9 10 00 00 00    	mov    r9d,0x10
  e3992b:	41 89 d8             	mov    r8d,ebx
  e3992e:	89 c6                	mov    esi,eax
  e39930:	48 8b 05 91 4b 05 01 	mov    rax,QWORD PTR [rip+0x1054b91]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e39937:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e3993b:	e8 02 19 69 ff       	call   4cb242 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c8>
