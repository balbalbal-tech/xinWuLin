
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005100ac <_ZN15KPlayerEventManD1Ev@@Base+0x56>:
  5100ac:	55                   	push   rbp
  5100ad:	48 89 e5             	mov    rbp,rsp
  5100b0:	48 83 ec 10          	sub    rsp,0x10
  5100b4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5100b8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5100bc:	be 00 00 00 00       	mov    esi,0x0
  5100c1:	48 89 c7             	mov    rdi,rax
  5100c4:	e8 47 00 00 00       	call   510110 <_ZN15KPlayerEventManD1Ev@@Base+0xba>
  5100c9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5100cd:	c6 40 18 00          	mov    BYTE PTR [rax+0x18],0x0
  5100d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5100d5:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5100dc:	c9                   	leave
  5100dd:	c3                   	ret
  5100de:	55                   	push   rbp
  5100df:	48 89 e5             	mov    rbp,rsp
  5100e2:	48 83 ec 10          	sub    rsp,0x10
  5100e6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5100ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5100ee:	be 00 00 00 00       	mov    esi,0x0
  5100f3:	48 89 c7             	mov    rdi,rax
  5100f6:	e8 15 00 00 00       	call   510110 <_ZN15KPlayerEventManD1Ev@@Base+0xba>
  5100fb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5100ff:	c6 40 18 00          	mov    BYTE PTR [rax+0x18],0x0
  510103:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  510107:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  51010e:	c9                   	leave
  51010f:	c3                   	ret
  510110:	55                   	push   rbp
  510111:	48 89 e5             	mov    rbp,rsp
  510114:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  510118:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  51011c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  510120:	c6 40 0d 00          	mov    BYTE PTR [rax+0xd],0x0
  510124:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  510128:	c6 40 0e 01          	mov    BYTE PTR [rax+0xe],0x1
  51012c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  510130:	c7 40 04 00 00 00 00 	mov    DWORD PTR [rax+0x4],0x0
  510137:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51013b:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  510141:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  510145:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  51014c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  510150:	c6 40 0c ff          	mov    BYTE PTR [rax+0xc],0xff
  510154:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  510158:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  51015c:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  510160:	c9                   	leave
  510161:	c3                   	ret
  510162:	55                   	push   rbp
  510163:	48 89 e5             	mov    rbp,rsp
  510166:	53                   	push   rbx
  510167:	48 83 ec 68          	sub    rsp,0x68
  51016b:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  51016f:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  510172:	89 d0                	mov    eax,edx
  510174:	88 45 b0             	mov    BYTE PTR [rbp-0x50],al
  510177:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51017b:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  51017f:	ba                   	.byte 0xba
