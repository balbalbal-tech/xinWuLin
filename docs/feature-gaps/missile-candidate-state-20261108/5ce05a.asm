Static verified ELF disassembly; nearest-symbol annotations removed.

  5ce05a:	55                   	push   rbp
  5ce05b:	48 89 e5             	mov    rbp,rsp
  5ce05e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5ce062:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce066:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5ce06d:	0f be d0             	movsx  edx,al
  5ce070:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce074:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5ce07b:	0f b6 c0             	movzx  eax,al
  5ce07e:	0f af c2             	imul   eax,edx
  5ce081:	83 c0 32             	add    eax,0x32
  5ce084:	89 c1                	mov    ecx,eax
  5ce086:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce08a:	0f b6 90 42 14 00 00 	movzx  edx,BYTE PTR [rax+0x1442]
  5ce091:	89 c8                	mov    eax,ecx
  5ce093:	0f af c2             	imul   eax,edx
  5ce096:	89 c2                	mov    edx,eax
  5ce098:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce09c:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5ce0a3:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ce0a6:	88 45 ff             	mov    BYTE PTR [rbp-0x1],al
  5ce0a9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0ad:	0f b6 80 42 14 00 00 	movzx  eax,BYTE PTR [rax+0x1442]
  5ce0b4:	3c ff                	cmp    al,0xff
  5ce0b6:	74 1a                	je     5ce0d2
  5ce0b8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0bc:	0f b6 80 42 14 00 00 	movzx  eax,BYTE PTR [rax+0x1442]
  5ce0c3:	8d 50 01             	lea    edx,[rax+0x1]
  5ce0c6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0ca:	88 90 42 14 00 00    	mov    BYTE PTR [rax+0x1442],dl
  5ce0d0:	eb 0b                	jmp    5ce0dd
  5ce0d2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0d6:	c6 80 42 14 00 00 01 	mov    BYTE PTR [rax+0x1442],0x1
  5ce0dd:	0f b6 45 ff          	movzx  eax,BYTE PTR [rbp-0x1]
  5ce0e1:	c9                   	leave
  5ce0e2:	c3                   	ret
