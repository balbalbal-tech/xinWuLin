
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007ed03c <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62a2>:
  7ed03c:	55                   	push   rbp
  7ed03d:	48 89 e5             	mov    rbp,rsp
  7ed040:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7ed044:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  7ed047:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  7ed04b:	78 09                	js     7ed056 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62bc>
  7ed04d:	81 7d f4 ff ff 00 00 	cmp    DWORD PTR [rbp-0xc],0xffff
  7ed054:	7e 07                	jle    7ed05d <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62c3>
  7ed056:	b8 ff ff ff ff       	mov    eax,0xffffffff
  7ed05b:	eb 0d                	jmp    7ed06a <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62d0>
  7ed05d:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  7ed060:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7ed064:	48 63 d2             	movsxd rdx,edx
  7ed067:	8b 04 d0             	mov    eax,DWORD PTR [rax+rdx*8]
  7ed06a:	c9                   	leave
  7ed06b:	c3                   	ret
  7ed06c:	55                   	push   rbp
  7ed06d:	48 89 e5             	mov    rbp,rsp
  7ed070:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7ed074:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  7ed077:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  7ed07a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7ed07e:	48 63 d2             	movsxd rdx,edx
  7ed081:	8b 04 d0             	mov    eax,DWORD PTR [rax+rdx*8]
  7ed084:	c9                   	leave
  7ed085:	c3                   	ret
