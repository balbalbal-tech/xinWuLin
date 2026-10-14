
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000051eba8 <_ZN15KPlayerEventManD1Ev@@Base+0xeb52>:
  51eba8:	55                   	push   rbp
  51eba9:	48 89 e5             	mov    rbp,rsp
  51ebac:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  51ebb0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ebb4:	c7 80 08 00 04 00 00 	mov    DWORD PTR [rax+0x40008],0x0
  51ebbb:	00 00 00 
  51ebbe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ebc2:	48 c7 80 10 00 04 00 	mov    QWORD PTR [rax+0x40010],0x0
  51ebc9:	00 00 00 00 
  51ebcd:	c9                   	leave
  51ebce:	c3                   	ret
  51ebcf:	90                   	nop
  51ebd0:	55                   	push   rbp
  51ebd1:	48 89 e5             	mov    rbp,rsp
  51ebd4:	48 83 ec 10          	sub    rsp,0x10
  51ebd8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  51ebdc:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  51ebe0:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  51ebe4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ebe8:	48 89 d6             	mov    rsi,rdx
  51ebeb:	48 89 c7             	mov    rdi,rax
  51ebee:	e8 1b 01 00 00       	call   51ed0e <_ZN15KPlayerEventManD1Ev@@Base+0xecb8>
  51ebf3:	48 8b 05 6e f3 96 01 	mov    rax,QWORD PTR [rip+0x196f36e]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  51ebfa:	48 89 c7             	mov    rdi,rax
  51ebfd:	e8 88 5e fb ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  51ec02:	89 c2                	mov    edx,eax
  51ec04:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ec08:	89 90 08 00 04 00    	mov    DWORD PTR [rax+0x40008],edx
  51ec0e:	c9                   	leave
  51ec0f:	c3                   	ret
