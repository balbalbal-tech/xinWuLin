
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000076997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>:
  76997c:	55                   	push   rbp
  76997d:	48 89 e5             	mov    rbp,rsp
  769980:	48 83 ec 20          	sub    rsp,0x20
  769984:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  769988:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  76998b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  76998f:	48 8d 48 68          	lea    rcx,[rax+0x68]
  769993:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  769996:	89 c2                	mov    edx,eax
  769998:	be 00 00 00 00       	mov    esi,0x0
  76999d:	48 89 cf             	mov    rdi,rcx
  7699a0:	e8 75 a6 fd ff       	call   74401a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x14446>
  7699a5:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  7699a8:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  7699ac:	7e 50                	jle    7699fe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39e2a>
  7699ae:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  7699b1:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  7699b5:	48 63 d0             	movsxd rdx,eax
  7699b8:	48 89 d0             	mov    rax,rdx
  7699bb:	48 c1 e0 02          	shl    rax,0x2
  7699bf:	48 01 d0             	add    rax,rdx
  7699c2:	48 c1 e0 02          	shl    rax,0x2
  7699c6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7699ca:	48 05 a0 02 00 00    	add    rax,0x2a0
  7699d0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  7699d3:	85 c0                	test   eax,eax
  7699d5:	7e 27                	jle    7699fe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39e2a>
  7699d7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  7699da:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  7699de:	48 63 d0             	movsxd rdx,eax
  7699e1:	48 89 d0             	mov    rax,rdx
  7699e4:	48 c1 e0 02          	shl    rax,0x2
  7699e8:	48 01 d0             	add    rax,rdx
  7699eb:	48 c1 e0 02          	shl    rax,0x2
  7699ef:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7699f3:	48 05 a0 02 00 00    	add    rax,0x2a0
  7699f9:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  7699fc:	eb 05                	jmp    769a03 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39e2f>
  7699fe:	b8 00 00 00 00       	mov    eax,0x0
  769a03:	c9                   	leave
  769a04:	c3                   	ret
