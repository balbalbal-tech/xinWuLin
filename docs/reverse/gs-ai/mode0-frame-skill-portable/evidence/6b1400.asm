
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006b1400 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x761e>:
  6b1400:	55                   	push   rbp
  6b1401:	48 89 e5             	mov    rbp,rsp
  6b1404:	53                   	push   rbx
  6b1405:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  6b1409:	89 75 ec             	mov    DWORD PTR [rbp-0x14],esi
  6b140c:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  6b140f:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6b1412:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6b1415:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  6b1419:	48 63 da             	movsxd rbx,edx
  6b141c:	48 63 d0             	movsxd rdx,eax
  6b141f:	48 89 d0             	mov    rax,rdx
  6b1422:	48 c1 e0 02          	shl    rax,0x2
  6b1426:	48 01 d0             	add    rax,rdx
  6b1429:	48 01 c0             	add    rax,rax
  6b142c:	48 01 d0             	add    rax,rdx
  6b142f:	48 c1 e0 03          	shl    rax,0x3
  6b1433:	48 01 d8             	add    rax,rbx
  6b1436:	48 83 c0 24          	add    rax,0x24
  6b143a:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  6b143e:	5b                   	pop    rbx
  6b143f:	c9                   	leave
  6b1440:	c3                   	ret
