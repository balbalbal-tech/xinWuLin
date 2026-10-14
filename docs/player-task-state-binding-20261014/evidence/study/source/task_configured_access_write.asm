
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e6c44 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x79b6>:
  7e6c44:	55                   	push   rbp
  7e6c45:	48 89 e5             	mov    rbp,rsp
  7e6c48:	53                   	push   rbx
  7e6c49:	48 83 ec 38          	sub    rsp,0x38
  7e6c4d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  7e6c51:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  7e6c54:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  7e6c57:	89 c8                	mov    eax,ecx
  7e6c59:	88 45 cc             	mov    BYTE PTR [rbp-0x34],al
  7e6c5c:	e8 73 00 00 00       	call   7e6cd4 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7a46>
  7e6c61:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  7e6c64:	89 d6                	mov    esi,edx
  7e6c66:	48 89 c7             	mov    rdi,rax
  7e6c69:	e8 ce 63 00 00       	call   7ed03c <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62a2>
  7e6c6e:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  7e6c71:	0f b6 4d cc          	movzx  ecx,BYTE PTR [rbp-0x34]
  7e6c75:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  7e6c78:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  7e6c7b:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  7e6c7e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7e6c82:	41 89 f0             	mov    r8d,esi
  7e6c85:	89 de                	mov    esi,ebx
  7e6c87:	48 89 c7             	mov    rdi,rax
  7e6c8a:	e8 83 f5 ff ff       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  7e6c8f:	48 83 c4 38          	add    rsp,0x38
  7e6c93:	5b                   	pop    rbx
  7e6c94:	c9                   	leave
  7e6c95:	c3                   	ret
