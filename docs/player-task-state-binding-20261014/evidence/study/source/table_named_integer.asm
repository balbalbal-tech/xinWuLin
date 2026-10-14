
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5ae5c <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xea8>:
  f5ae5c:	55                   	push   rbp
  f5ae5d:	48 89 e5             	mov    rbp,rsp
  f5ae60:	53                   	push   rbx
  f5ae61:	48 83 ec 68          	sub    rsp,0x68
  f5ae65:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f5ae69:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  f5ae6c:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  f5ae70:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  f5ae73:	4c 89 45 98          	mov    QWORD PTR [rbp-0x68],r8
  f5ae77:	44 89 4d 94          	mov    DWORD PTR [rbp-0x6c],r9d
  f5ae7b:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f5ae82:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  f5ae86:	74 23                	je     f5aeab <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xef7>
  f5ae88:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5ae8c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5ae8f:	48 83 c0 18          	add    rax,0x18
  f5ae93:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5ae96:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  f5ae9a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f5ae9e:	48 89 ce             	mov    rsi,rcx
  f5aea1:	48 89 d7             	mov    rdi,rdx
  f5aea4:	ff d0                	call   rax
  f5aea6:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  f5aea9:	eb 16                	jmp    f5aec1 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xf0d>
  f5aeab:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  f5aeaf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5aeb3:	48 89 d6             	mov    rsi,rdx
  f5aeb6:	48 89 c7             	mov    rdi,rax
  f5aeb9:	e8 c8 fc ff ff       	call   f5ab86 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xbd2>
  f5aebe:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  f5aec1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f5aec4:	8d 70 ff             	lea    esi,[rax-0x1]
  f5aec7:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  f5aeca:	8d 58 ff             	lea    ebx,[rax-0x1]
  f5aecd:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f5aed1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5aed5:	41 b8 20 00 00 00    	mov    r8d,0x20
  f5aedb:	48 89 d1             	mov    rcx,rdx
  f5aede:	89 f2                	mov    edx,esi
  f5aee0:	89 de                	mov    esi,ebx
  f5aee2:	48 89 c7             	mov    rdi,rax
  f5aee5:	e8 06 08 00 00       	call   f5b6f0 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x173c>
  f5aeea:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f5aeed:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  f5aef1:	75 14                	jne    f5af07 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xf53>
  f5aef3:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5aef7:	48 89 c7             	mov    rdi,rax
  f5aefa:	e8 99 03 4f ff       	call   44b298 <atoi@plt>
  f5aeff:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  f5af03:	89 02                	mov    DWORD PTR [rdx],eax
  f5af05:	eb 09                	jmp    f5af10 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xf5c>
  f5af07:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  f5af0b:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  f5af0e:	89 10                	mov    DWORD PTR [rax],edx
  f5af10:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f5af13:	48 83 c4 68          	add    rsp,0x68
  f5af17:	5b                   	pop    rbx
  f5af18:	c9                   	leave
  f5af19:	c3                   	ret
