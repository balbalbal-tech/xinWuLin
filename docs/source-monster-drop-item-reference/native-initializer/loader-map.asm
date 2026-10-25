
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000078bfa7:
  78bfa7:	48 8b 85 e8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x418]
  78bfae:	48 89 c7             	mov    rdi,rax
  78bfb1:	e8 96 69 00 00       	call   79294c
  78bfb6:	48 89 85 60 fd ff ff 	mov    QWORD PTR [rbp-0x2a0],rax
  78bfbd:	48 8b 85 e8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x418]
  78bfc4:	48 8d 95 40 fd ff ff 	lea    rdx,[rbp-0x2c0]
  78bfcb:	48 89 d6             	mov    rsi,rdx
  78bfce:	48 89 c7             	mov    rdi,rax
  78bfd1:	e8 50 69 00 00       	call   792926
  78bfd6:	48 89 85 70 fd ff ff 	mov    QWORD PTR [rbp-0x290],rax
  78bfdd:	48 8d 95 60 fd ff ff 	lea    rdx,[rbp-0x2a0]
  78bfe4:	48 8d 85 70 fd ff ff 	lea    rax,[rbp-0x290]
  78bfeb:	48 89 d6             	mov    rsi,rdx
  78bfee:	48 89 c7             	mov    rdi,rax
  78bff1:	e8 70 69 00 00       	call   792966
  78bff6:	84 c0                	test   al,al
  78bff8:	74 44                	je     78c03e
  78bffa:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  78bffd:	8d 70 01             	lea    esi,[rax+0x1]
  78c000:	0f b7 85 42 fd ff ff 	movzx  eax,WORD PTR [rbp-0x2be]
  78c007:	0f b7 c8             	movzx  ecx,ax
  78c00a:	0f b6 85 41 fd ff ff 	movzx  eax,BYTE PTR [rbp-0x2bf]
  78c011:	0f b6 d0             	movzx  edx,al
  78c014:	0f b6 85 40 fd ff ff 	movzx  eax,BYTE PTR [rbp-0x2c0]
  78c01b:	0f b6 c0             	movzx  eax,al
  78c01e:	48 8b 9d e0 fb ff ff 	mov    rbx,QWORD PTR [rbp-0x420]
  78c025:	49 89 d9             	mov    r9,rbx
  78c028:	41 89 f0             	mov    r8d,esi
  78c02b:	89 c6                	mov    esi,eax
  78c02d:	48 8d 3d 4c 31 c6 00 	lea    rdi,[rip+0xc6314c]        # 13ef180
  78c034:	b8 00 00 00 00       	mov    eax,0x0
  78c039:	e8 2a ee cb ff       	call   44ae68
  78c03e:	48 8d 95 f0 fb ff ff 	lea    rdx,[rbp-0x410]
  78c045:	48 8d 8d 40 fd ff ff 	lea    rcx,[rbp-0x2c0]
  78c04c:	48 8d 85 b0 fe ff ff 	lea    rax,[rbp-0x150]
  78c053:	48 89 ce             	mov    rsi,rcx
  78c056:	48 89 c7             	mov    rdi,rax
  78c059:	e8 2a 69 00 00       	call   792988
  78c05e:	48 8d 95 b0 fe ff ff 	lea    rdx,[rbp-0x150]
  78c065:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  78c06c:	48 89 d6             	mov    rsi,rdx
  78c06f:	48 89 c7             	mov    rdi,rax
  78c072:	e8 b9 69 00 00       	call   792a30
  78c077:	48 8b 85 e8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x418]
  78c07e:	48 8d 95 90 fd ff ff 	lea    rdx,[rbp-0x270]
  78c085:	48 89 d6             	mov    rsi,rdx
  78c088:	48 89 c7             	mov    rdi,rax
  78c08b:	e8 46 6a 00 00       	call   792ad6
  78c090:	48 89 c1             	mov    rcx,rax
  78c093:	89 d0                	mov    eax,edx
  78c095:	48 89 8d d0 fb ff ff 	mov    QWORD PTR [rbp-0x430],rcx
  78c09c:	89 85 d8 fb ff ff    	mov    DWORD PTR [rbp-0x428],eax
  78c0a2:	48 8b 85 d0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x430]
  78c0a9:	48 89 85 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],rax
  78c0b0:	0f b6 85 d8 fb ff ff 	movzx  eax,BYTE PTR [rbp-0x428]
  78c0b7:	88 85 88 fd ff ff    	mov    BYTE PTR [rbp-0x278],al
  78c0bd:	eb 0a                	jmp    78c0c9
  78c0bf:	90                   	nop
  78c0c0:	eb 07                	jmp    78c0c9
  78c0c2:	90                   	nop
  78c0c3:	eb 04                	jmp    78c0c9
  78c0c5:	90                   	nop
  78c0c6:	eb 01                	jmp    78c0c9
  78c0c8:	90                   	nop
  78c0c9:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  78c0cd:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  78c0d0:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  78c0d3:	0f 9c c0             	setl   al
  78c0d6:	84 c0                	test   al,al
  78c0d8:	0f 85 47 e2 ff ff    	jne    78a325
