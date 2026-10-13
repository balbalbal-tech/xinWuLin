
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005bbd02 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a434>:
  5bbd02:	55                   	push   rbp
  5bbd03:	48 89 e5             	mov    rbp,rsp
  5bbd06:	48 83 ec 10          	sub    rsp,0x10
  5bbd0a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5bbd0e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bbd12:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5bbd19:	00 00 00 
  5bbd1c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bbd20:	0f b7 80 bc 18 00 00 	movzx  eax,WORD PTR [rax+0x18bc]
  5bbd27:	0f bf d0             	movsx  edx,ax
  5bbd2a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bbd2e:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5bbd34:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bbd38:	be 03 00 00 00       	mov    esi,0x3
  5bbd3d:	48 89 c7             	mov    rdi,rax
  5bbd40:	e8 81 f1 fe ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5bbd45:	b8 01 00 00 00       	mov    eax,0x1
  5bbd4a:	c9                   	leave
  5bbd4b:	c3                   	ret
