
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006b13e4 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x7602>:
  6b13e4:	55                   	push   rbp
  6b13e5:	48 89 e5             	mov    rbp,rsp
  6b13e8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b13ec:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6b13ef:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  6b13f2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b13f6:	48 63 d2             	movsxd rdx,edx
  6b13f9:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6b13fd:	c9                   	leave
  6b13fe:	c3                   	ret
