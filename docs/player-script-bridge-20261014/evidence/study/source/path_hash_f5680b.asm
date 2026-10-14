
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>:
  f5680b:	55                                              	push   rbp
  f5680c:	48 89 e5                                        	mov    rbp,rsp
  f5680f:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  f56813:	c7 45 f4 00 00 00 00                            	mov    DWORD PTR [rbp-0xc],0x0
  f5681a:	c6 45 fb 00                                     	mov    BYTE PTR [rbp-0x5],0x0
  f5681e:	c7 45 fc 00 00 00 00                            	mov    DWORD PTR [rbp-0x4],0x0
  f56825:	eb 6d                                           	jmp    f56894 <_ZN17KStateChessConfigD1Ev@@Base+0x29ce>
  f56827:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  f5682a:	48 98                                           	cdqe
  f5682c:	48 03 45 e8                                     	add    rax,QWORD PTR [rbp-0x18]
  f56830:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  f56833:	88 45 fb                                        	mov    BYTE PTR [rbp-0x5],al
  f56836:	80 7d fb 40                                     	cmp    BYTE PTR [rbp-0x5],0x40
  f5683a:	7e 12                                           	jle    f5684e <_ZN17KStateChessConfigD1Ev@@Base+0x2988>
  f5683c:	80 7d fb 5a                                     	cmp    BYTE PTR [rbp-0x5],0x5a
  f56840:	7f 0c                                           	jg     f5684e <_ZN17KStateChessConfigD1Ev@@Base+0x2988>
  f56842:	0f b6 45 fb                                     	movzx  eax,BYTE PTR [rbp-0x5]
  f56846:	83 c0 20                                        	add    eax,0x20
  f56849:	88 45 fb                                        	mov    BYTE PTR [rbp-0x5],al
  f5684c:	eb 0a                                           	jmp    f56858 <_ZN17KStateChessConfigD1Ev@@Base+0x2992>
  f5684e:	80 7d fb 2f                                     	cmp    BYTE PTR [rbp-0x5],0x2f
  f56852:	75 04                                           	jne    f56858 <_ZN17KStateChessConfigD1Ev@@Base+0x2992>
  f56854:	c6 45 fb 5c                                     	mov    BYTE PTR [rbp-0x5],0x5c
  f56858:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  f5685b:	8d 50 01                                        	lea    edx,[rax+0x1]
  f5685e:	0f be 45 fb                                     	movsx  eax,BYTE PTR [rbp-0x5]
  f56862:	0f af c2                                        	imul   eax,edx
  f56865:	89 c2                                           	mov    edx,eax
  f56867:	03 55 f4                                        	add    edx,DWORD PTR [rbp-0xc]
  f5686a:	81 fa 0b 00 00 80                               	cmp    edx,0x8000000b
  f56870:	0f 93 c0                                        	setae  al
  f56873:	0f b6 c0                                        	movzx  eax,al
  f56876:	69 c0 0b 00 00 80                               	imul   eax,eax,0x8000000b
  f5687c:	89 d1                                           	mov    ecx,edx
  f5687e:	29 c1                                           	sub    ecx,eax
  f56880:	89 c8                                           	mov    eax,ecx
  f56882:	89 c2                                           	mov    edx,eax
  f56884:	c1 e2 04                                        	shl    edx,0x4
  f56887:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  f5688a:	89 45 f4                                        	mov    DWORD PTR [rbp-0xc],eax
  f5688d:	f7 5d f4                                        	neg    DWORD PTR [rbp-0xc]
  f56890:	83 45 fc 01                                     	add    DWORD PTR [rbp-0x4],0x1
  f56894:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  f56897:	48 98                                           	cdqe
  f56899:	48 03 45 e8                                     	add    rax,QWORD PTR [rbp-0x18]
  f5689d:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  f568a0:	84 c0                                           	test   al,al
  f568a2:	0f 95 c0                                        	setne  al
  f568a5:	84 c0                                           	test   al,al
  f568a7:	0f 85 7a ff ff ff                               	jne    f56827 <_ZN17KStateChessConfigD1Ev@@Base+0x2961>
  f568ad:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  f568b0:	35 78 56 34 12                                  	xor    eax,0x12345678
  f568b5:	c9                                              	leave
  f568b6:	c3                                              	ret
