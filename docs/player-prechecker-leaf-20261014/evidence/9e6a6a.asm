
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000009e6a6a <_ZN9KChatCtrlD1Ev@@Base+0x28e>:
  9e6a6a:	55                   	push   rbp
  9e6a6b:	48 89 e5             	mov    rbp,rsp
  9e6a6e:	53                   	push   rbx
  9e6a6f:	48 83 ec 28          	sub    rsp,0x28
  9e6a73:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  9e6a77:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  9e6a7b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9e6a7f:	8b 00                	mov    eax,DWORD PTR [rax]
  9e6a81:	85 c0                	test   eax,eax
  9e6a83:	74 50                	je     9e6ad5 <_ZN9KChatCtrlD1Ev@@Base+0x2f9>
  9e6a85:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9e6a89:	8b 00                	mov    eax,DWORD PTR [rax]
  9e6a8b:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  9e6a8f:	48 81 c2 f8 68 00 00 	add    rdx,0x68f8
  9e6a96:	89 c6                	mov    esi,eax
  9e6a98:	48 89 d7             	mov    rdi,rdx
  9e6a9b:	e8 42 f7 df ff       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  9e6aa0:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  9e6aa3:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  9e6aa7:	74 2c                	je     9e6ad5 <_ZN9KChatCtrlD1Ev@@Base+0x2f9>
  9e6aa9:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  9e6aac:	8d 50 01             	lea    edx,[rax+0x1]
  9e6aaf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9e6ab3:	8b 00                	mov    eax,DWORD PTR [rax]
  9e6ab5:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  9e6ab9:	48 8d 99 f8 68 00 00 	lea    rbx,[rcx+0x68f8]
  9e6ac0:	41 b8 00 00 00 00    	mov    r8d,0x0
  9e6ac6:	b9 00 00 00 00       	mov    ecx,0x0
  9e6acb:	89 c6                	mov    esi,eax
  9e6acd:	48 89 df             	mov    rdi,rbx
  9e6ad0:	e8 3d f7 df ff       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  9e6ad5:	48 83 c4 28          	add    rsp,0x28
  9e6ad9:	5b                   	pop    rbx
  9e6ada:	c9                   	leave
  9e6adb:	c3                   	ret
