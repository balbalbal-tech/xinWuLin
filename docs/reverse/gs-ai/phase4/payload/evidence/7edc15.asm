
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000007edc15:
  7edc15:	55                   	push   rbp
  7edc16:	48 89 e5             	mov    rbp,rsp
  7edc19:	41 54                	push   r12
  7edc1b:	53                   	push   rbx
  7edc1c:	48 81 ec 10 01 00 00 	sub    rsp,0x110
  7edc23:	89 bd fc fe ff ff    	mov    DWORD PTR [rbp-0x104],edi
  7edc29:	48 89 b5 f0 fe ff ff 	mov    QWORD PTR [rbp-0x110],rsi
  7edc30:	48 89 8d 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rcx
  7edc37:	4c 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],r8
  7edc3e:	4c 89 8d 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],r9
  7edc45:	0f b6 c0             	movzx  eax,al
  7edc48:	48 8d 0c 85 00 00 00 	lea    rcx,[rax*4+0x0]
  7edc4f:	00 
  7edc50:	48 8d 05 29 00 00 00 	lea    rax,[rip+0x29]        # 7edc80
  7edc57:	48 29 c8             	sub    rax,rcx
  7edc5a:	48 8d 4d ef          	lea    rcx,[rbp-0x11]
  7edc5e:	ff e0                	jmp    rax
  7edc60:	0f 29 79 f1          	movaps XMMWORD PTR [rcx-0xf],xmm7
  7edc64:	0f 29 71 e1          	movaps XMMWORD PTR [rcx-0x1f],xmm6
  7edc68:	0f 29 69 d1          	movaps XMMWORD PTR [rcx-0x2f],xmm5
  7edc6c:	0f 29 61 c1          	movaps XMMWORD PTR [rcx-0x3f],xmm4
  7edc70:	0f 29 59 b1          	movaps XMMWORD PTR [rcx-0x4f],xmm3
  7edc74:	0f 29 51 a1          	movaps XMMWORD PTR [rcx-0x5f],xmm2
  7edc78:	0f 29 49 91          	movaps XMMWORD PTR [rcx-0x6f],xmm1
  7edc7c:	0f 29 41 81          	movaps XMMWORD PTR [rcx-0x7f],xmm0
  7edc80:	48 89 95 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdx
  7edc87:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  7edc8d:	89 c6                	mov    esi,eax
  7edc8f:	48 8b 05 0a f6 69 01 	mov    rax,QWORD PTR [rip+0x169f60a]        # 1e8d2a0
  7edc96:	48 89 c7             	mov    rdi,rax
  7edc99:	e8 7e 87 f0 ff       	call   6f641c
  7edc9e:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  7edca5:	48 83 bd 30 ff ff ff 	cmp    QWORD PTR [rbp-0xd0],0x0
  7edcac:	00 
  7edcad:	75 0a                	jne    7edcb9
  7edcaf:	bb 00 00 00 00       	mov    ebx,0x0
  7edcb4:	e9 84 01 00 00       	jmp    7ede3d
  7edcb9:	c7 85 3c ff ff ff 00 	mov    DWORD PTR [rbp-0xc4],0x0
  7edcc0:	00 00 00 
  7edcc3:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  7edcca:	c7 00 18 00 00 00    	mov    DWORD PTR [rax],0x18
  7edcd0:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  7edcd7:	c7 40 04 30 00 00 00 	mov    DWORD PTR [rax+0x4],0x30
  7edcde:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  7edce5:	48 8d 55 10          	lea    rdx,[rbp+0x10]
  7edce9:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  7edced:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  7edcf4:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  7edcfb:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  7edcff:	c7 85 0c ff ff ff 00 	mov    DWORD PTR [rbp-0xf4],0x0
  7edd06:	00 00 00 
  7edd09:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edd10:	66 0f 57 c0          	xorpd  xmm0,xmm0
  7edd14:	48 89 c7             	mov    rdi,rax
  7edd17:	e8 8a 9e 77 00       	call   f67ba6
  7edd1c:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edd23:	48 8d 35 68 59 c1 00 	lea    rsi,[rip+0xc15968]        # 1403692
  7edd2a:	48 89 c7             	mov    rdi,rax
  7edd2d:	e8 78 9d 77 00       	call   f67aaa
  7edd32:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edd39:	66 0f 57 c0          	xorpd  xmm0,xmm0
  7edd3d:	48 89 c7             	mov    rdi,rax
  7edd40:	e8 61 9e 77 00       	call   f67ba6
  7edd45:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edd4c:	48 8d 35 4b 59 c1 00 	lea    rsi,[rip+0xc1594b]        # 140369e
  7edd53:	48 89 c7             	mov    rdi,rax
  7edd56:	e8 4f 9d 77 00       	call   f67aaa
  7edd5b:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edd62:	f2 0f 10 05 56 71 c1 	movsd  xmm0,QWORD PTR [rip+0xc17156]        # 1404ec0
  7edd69:	00 
  7edd6a:	48 89 c7             	mov    rdi,rax
  7edd6d:	e8 34 9e 77 00       	call   f67ba6
  7edd72:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edd79:	48 8d 35 27 59 c1 00 	lea    rsi,[rip+0xc15927]        # 14036a7
  7edd80:	48 89 c7             	mov    rdi,rax
  7edd83:	e8 22 9d 77 00       	call   f67aaa
  7edd88:	48 8d 95 0c ff ff ff 	lea    rdx,[rbp-0xf4]
  7edd8f:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edd96:	48 89 d6             	mov    rsi,rdx
  7edd99:	48 89 c7             	mov    rdi,rax
  7edd9c:	e8 ad 9b 77 00       	call   f6794e
  7edda1:	48 8d 8d 10 ff ff ff 	lea    rcx,[rbp-0xf0]
  7edda8:	48 8b 95 e8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x118]
  7eddaf:	48 8b 9d f0 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x110]
  7eddb6:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7eddbd:	49 89 c8             	mov    r8,rcx
  7eddc0:	48 89 d1             	mov    rcx,rdx
  7eddc3:	ba 00 00 00 00       	mov    edx,0x0
  7eddc8:	48 89 de             	mov    rsi,rbx
  7eddcb:	48 89 c7             	mov    rdi,rax
  7eddce:	e8 d5 8a 77 00       	call   f668a8
  7eddd3:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  7eddd9:	8b 95 0c ff ff ff    	mov    edx,DWORD PTR [rbp-0xf4]
  7edddf:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  7edde6:	89 d6                	mov    esi,edx
  7edde8:	48 89 c7             	mov    rdi,rax
  7eddeb:	e8 9e 9b 77 00       	call   f6798e
  7eddf0:	8b 9d 3c ff ff ff    	mov    ebx,DWORD PTR [rbp-0xc4]
  7eddf6:	eb 45                	jmp    7ede3d
  7eddf8:	48 89 c7             	mov    rdi,rax
  7eddfb:	e8 58 d0 c5 ff       	call   44ae58
  7ede00:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  7ede06:	89 c6                	mov    esi,eax
  7ede08:	48 8d 3d a9 58 c1 00 	lea    rdi,[rip+0xc158a9]        # 14036b8
  7ede0f:	b8 00 00 00 00       	mov    eax,0x0
  7ede14:	e8 4f d0 c5 ff       	call   44ae68
  7ede19:	bb 00 00 00 00       	mov    ebx,0x0
  7ede1e:	e8 95 dc c5 ff       	call   44bab8
  7ede23:	eb 18                	jmp    7ede3d
  7ede25:	89 d3                	mov    ebx,edx
  7ede27:	49 89 c4             	mov    r12,rax
  7ede2a:	e8 89 dc c5 ff       	call   44bab8
  7ede2f:	4c 89 e0             	mov    rax,r12
  7ede32:	48 63 d3             	movsxd rdx,ebx
  7ede35:	48 89 c7             	mov    rdi,rax
  7ede38:	e8 eb d9 c5 ff       	call   44b828
  7ede3d:	89 d8                	mov    eax,ebx
  7ede3f:	48 81 c4 10 01 00 00 	add    rsp,0x110
  7ede46:	5b                   	pop    rbx
  7ede47:	41 5c                	pop    r12
  7ede49:	c9                   	leave
  7ede4a:	c3                   	ret
