
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000008d5b38 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x2ad10>:
  8d5b38:	55                   	push   rbp
  8d5b39:	48 89 e5             	mov    rbp,rsp
  8d5b3c:	48 81 ec e0 00 00 00 	sub    rsp,0xe0
  8d5b43:	89 bd 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],edi
  8d5b49:	48 89 95 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rdx
  8d5b50:	48 89 8d 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rcx
  8d5b57:	4c 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],r8
  8d5b5e:	4c 89 8d 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],r9
  8d5b65:	0f b6 c0             	movzx  eax,al
  8d5b68:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  8d5b6f:	00 
  8d5b70:	48 8d 05 29 00 00 00 	lea    rax,[rip+0x29]        # 8d5ba0 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x2ad78>
  8d5b77:	48 29 d0             	sub    rax,rdx
  8d5b7a:	48 8d 55 ff          	lea    rdx,[rbp-0x1]
  8d5b7e:	ff e0                	jmp    rax
  8d5b80:	0f 29 7a f1          	movaps XMMWORD PTR [rdx-0xf],xmm7
  8d5b84:	0f 29 72 e1          	movaps XMMWORD PTR [rdx-0x1f],xmm6
  8d5b88:	0f 29 6a d1          	movaps XMMWORD PTR [rdx-0x2f],xmm5
  8d5b8c:	0f 29 62 c1          	movaps XMMWORD PTR [rdx-0x3f],xmm4
  8d5b90:	0f 29 5a b1          	movaps XMMWORD PTR [rdx-0x4f],xmm3
  8d5b94:	0f 29 52 a1          	movaps XMMWORD PTR [rdx-0x5f],xmm2
  8d5b98:	0f 29 4a 91          	movaps XMMWORD PTR [rdx-0x6f],xmm1
  8d5b9c:	0f 29 42 81          	movaps XMMWORD PTR [rdx-0x7f],xmm0
  8d5ba0:	48 89 b5 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rsi
  8d5ba7:	48 83 bd 20 ff ff ff 	cmp    QWORD PTR [rbp-0xe0],0x0
  8d5bae:	00 
  8d5baf:	74 5a                	je     8d5c0b <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x2ade3>
  8d5bb1:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  8d5bb8:	c7 00 10 00 00 00    	mov    DWORD PTR [rax],0x10
  8d5bbe:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  8d5bc5:	c7 40 04 30 00 00 00 	mov    DWORD PTR [rax+0x4],0x30
  8d5bcc:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  8d5bd3:	48 8d 55 10          	lea    rdx,[rbp+0x10]
  8d5bd7:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  8d5bdb:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  8d5be2:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  8d5be9:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  8d5bed:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  8d5bf4:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  8d5bfb:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  8d5c01:	48 89 ce             	mov    rsi,rcx
  8d5c04:	89 c7                	mov    edi,eax
  8d5c06:	e8 03 00 00 00       	call   8d5c0e <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x2ade6>
  8d5c0b:	c9                   	leave
  8d5c0c:	c3                   	ret
