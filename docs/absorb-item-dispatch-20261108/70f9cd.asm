
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

000000000070f9cd <.data+0x30f9cd>:
  70f9cd:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70f9d0:	48 98                	cdqe
  70f9d2:	48 c1 e0 03          	shl    rax,0x3
  70f9d6:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70f9dd:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70f9e0:	66 85 c0             	test   ax,ax
  70f9e3:	0f 8e 24 10 00 00    	jle    0x710a0d
  70f9e9:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70f9ec:	48 98                	cdqe
  70f9ee:	48 c1 e0 03          	shl    rax,0x3
  70f9f2:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70f9f9:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70f9fc:	66 3d 81 02          	cmp    ax,0x281
  70fa00:	0f 8f 07 10 00 00    	jg     0x710a0d
  70fa06:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fa09:	48 98                	cdqe
  70fa0b:	48 c1 e0 03          	shl    rax,0x3
  70fa0f:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fa16:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fa19:	0f bf d0             	movsx  edx,ax
  70fa1c:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fa23:	48 63 d2             	movsxd rdx,edx
  70fa26:	48 83 c2 01          	add    rdx,0x1
  70fa2a:	48 c1 e2 04          	shl    rdx,0x4
  70fa2e:	48 01 d0             	add    rax,rdx
  70fa31:	48 83 c0 08          	add    rax,0x8
  70fa35:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70fa38:	48 85 c0             	test   rax,rax
  70fa3b:	0f 84 cc 0f 00 00    	je     0x710a0d
