
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e6cd4 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7a46>:
  7e6cd4:	55                   	push   rbp
  7e6cd5:	48 89 e5             	mov    rbp,rsp
  7e6cd8:	41 55                	push   r13
  7e6cda:	41 54                	push   r12
  7e6cdc:	53                   	push   rbx
  7e6cdd:	48 83 ec 08          	sub    rsp,0x8
  7e6ce1:	48 8d 05 d8 63 30 02 	lea    rax,[rip+0x23063d8]        # 2aed0c0 <g_pDockPriceTab@@Base+0x20820>
  7e6ce8:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  7e6ceb:	84 c0                	test   al,al
  7e6ced:	75 75                	jne    7e6d64 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7ad6>
  7e6cef:	48 8d 3d ca 63 30 02 	lea    rdi,[rip+0x23063ca]        # 2aed0c0 <g_pDockPriceTab@@Base+0x20820>
  7e6cf6:	e8 fd 45 c6 ff       	call   44b2f8 <__cxa_guard_acquire@plt>
  7e6cfb:	85 c0                	test   eax,eax
  7e6cfd:	0f 95 c0             	setne  al
  7e6d00:	84 c0                	test   al,al
  7e6d02:	74 60                	je     7e6d64 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7ad6>
  7e6d04:	bb 00 00 00 00       	mov    ebx,0x0
  7e6d09:	48 8d 3d d0 63 30 02 	lea    rdi,[rip+0x23063d0]        # 2aed0e0 <g_pDockPriceTab@@Base+0x20840>
  7e6d10:	e8 61 00 00 00       	call   7e6d76 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7ae8>
  7e6d15:	48 8d 3d a4 63 30 02 	lea    rdi,[rip+0x23063a4]        # 2aed0c0 <g_pDockPriceTab@@Base+0x20820>
  7e6d1c:	e8 27 49 c6 ff       	call   44b648 <__cxa_guard_release@plt>
  7e6d21:	48 8b 05 20 47 6a 01 	mov    rax,QWORD PTR [rip+0x16a4720]        # 1e8b448 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x16a46ae>
  7e6d28:	48 8b 15 59 69 6a 01 	mov    rdx,QWORD PTR [rip+0x16a6959]        # 1e8d688 <_ZTV12SysAllocator@@Base+0x4408>
  7e6d2f:	48 8d 35 aa 63 30 02 	lea    rsi,[rip+0x23063aa]        # 2aed0e0 <g_pDockPriceTab@@Base+0x20840>
  7e6d36:	48 89 c7             	mov    rdi,rax
  7e6d39:	e8 ba 4f c6 ff       	call   44bcf8 <__cxa_atexit@plt>
  7e6d3e:	eb 24                	jmp    7e6d64 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7ad6>
  7e6d40:	41 89 d4             	mov    r12d,edx
  7e6d43:	49 89 c5             	mov    r13,rax
  7e6d46:	84 db                	test   bl,bl
  7e6d48:	75 0c                	jne    7e6d56 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7ac8>
  7e6d4a:	48 8d 3d 6f 63 30 02 	lea    rdi,[rip+0x230636f]        # 2aed0c0 <g_pDockPriceTab@@Base+0x20820>
  7e6d51:	e8 c2 46 c6 ff       	call   44b418 <__cxa_guard_abort@plt>
  7e6d56:	4c 89 e8             	mov    rax,r13
  7e6d59:	49 63 d4             	movsxd rdx,r12d
  7e6d5c:	48 89 c7             	mov    rdi,rax
  7e6d5f:	e8 c4 4a c6 ff       	call   44b828 <_Unwind_Resume@plt>
  7e6d64:	48 8d 05 75 63 30 02 	lea    rax,[rip+0x2306375]        # 2aed0e0 <g_pDockPriceTab@@Base+0x20840>
  7e6d6b:	48 83 c4 08          	add    rsp,0x8
  7e6d6f:	5b                   	pop    rbx
  7e6d70:	41 5c                	pop    r12
  7e6d72:	41 5d                	pop    r13
  7e6d74:	c9                   	leave
  7e6d75:	c3                   	ret
  7e6d76:	55                   	push   rbp
  7e6d77:	48 89 e5             	mov    rbp,rsp
  7e6d7a:	48 83 ec 10          	sub    rsp,0x10
  7e6d7e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e6d82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e6d86:	ba 00 00 08 00       	mov    edx,0x80000
  7e6d8b:	be 00 00 00 00       	mov    esi,0x0
  7e6d90:	48 89 c7             	mov    rdi,rax
  7e6d93:	e8 d0 44 c6 ff       	call   44b268 <memset@plt>
  7e6d98:	c9                   	leave
  7e6d99:	c3                   	ret

00000000007e6d9a <_ZN17KPlayerTaskConfigD1Ev@@Base>:
  7e6d9a:	55                   	push   rbp
  7e6d9b:	48 89 e5             	mov    rbp,rsp
  7e6d9e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e6da2:	c9                   	leave
  7e6da3:	c3                   	ret
