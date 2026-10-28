
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009ddf2c:
  9ddf2c:	55                   	push   rbp
  9ddf2d:	48 89 e5             	mov    rbp,rsp
  9ddf30:	53                   	push   rbx
  9ddf31:	48 83 ec 48          	sub    rsp,0x48
  9ddf35:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  9ddf39:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9ddf3d:	48 89 c7             	mov    rdi,rax
  9ddf40:	e8 b2 6d 5a 00       	call   f84cf7
  9ddf45:	85 c0                	test   eax,eax
  9ddf47:	0f 9e c0             	setle  al
  9ddf4a:	84 c0                	test   al,al
  9ddf4c:	74 0a                	je     9ddf58
  9ddf4e:	b8 00 00 00 00       	mov    eax,0x0
  9ddf53:	e9 22 01 00 00       	jmp    9de07a
  9ddf58:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9ddf5c:	be 01 00 00 00       	mov    esi,0x1
  9ddf61:	48 89 c7             	mov    rdi,rax
  9ddf64:	e8 31 77 5a 00       	call   f8569a
  9ddf69:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9ddf6d:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  9ddf70:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  9ddf74:	7f 19                	jg     9ddf8f
  9ddf76:	48 8b 05 d3 d2 4a 01 	mov    rax,QWORD PTR [rip+0x14ad2d3]        # 1e8b250
  9ddf7d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  9ddf80:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  9ddf83:	7f 0a                	jg     9ddf8f
  9ddf85:	b8 00 00 00 00       	mov    eax,0x0
  9ddf8a:	e9 eb 00 00 00       	jmp    9de07a
  9ddf8f:	48 8b 05 32 05 4b 01 	mov    rax,QWORD PTR [rip+0x14b0532]        # 1e8e4c8
  9ddf96:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9ddf9d:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  9ddfa0:	89 d6                	mov    esi,edx
  9ddfa2:	48 89 c7             	mov    rdi,rax
  9ddfa5:	e8 84 d4 ad ff       	call   4bb42e
  9ddfaa:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  9ddfae:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  9ddfb3:	75 0a                	jne    9ddfbf
  9ddfb5:	b8 00 00 00 00       	mov    eax,0x0
  9ddfba:	e9 bb 00 00 00       	jmp    9de07a
  9ddfbf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9ddfc3:	be 02 00 00 00       	mov    esi,0x2
  9ddfc8:	48 89 c7             	mov    rdi,rax
  9ddfcb:	e8 ca 76 5a 00       	call   f8569a
  9ddfd0:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9ddfd4:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  9ddfd7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9ddfdb:	be 03 00 00 00       	mov    esi,0x3
  9ddfe0:	48 89 c7             	mov    rdi,rax
  9ddfe3:	e8 b2 76 5a 00       	call   f8569a
  9ddfe8:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9ddfec:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  9ddfef:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9ddff3:	be 04 00 00 00       	mov    esi,0x4
  9ddff8:	48 89 c7             	mov    rdi,rax
  9ddffb:	e8 9a 76 5a 00       	call   f8569a
  9de000:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de004:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  9de007:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9de00b:	be 05 00 00 00       	mov    esi,0x5
  9de010:	48 89 c7             	mov    rdi,rax
  9de013:	e8 82 76 5a 00       	call   f8569a
  9de018:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de01c:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  9de01f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9de023:	be 06 00 00 00       	mov    esi,0x6
  9de028:	48 89 c7             	mov    rdi,rax
  9de02b:	e8 6a 76 5a 00       	call   f8569a
  9de030:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de034:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  9de037:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9de03b:	48 8d 98 f8 0e 00 00 	lea    rbx,[rax+0xef8]
  9de042:	8b 7d ec             	mov    edi,DWORD PTR [rbp-0x14]
  9de045:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  9de048:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  9de04b:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  9de04e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  9de051:	41 89 f9             	mov    r9d,edi
  9de054:	41 89 f0             	mov    r8d,esi
  9de057:	89 c6                	mov    esi,eax
  9de059:	48 89 df             	mov    rdi,rbx
  9de05c:	e8 15 dd ba ff       	call   58bd76
  9de061:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9de065:	f2 0f 10 05 0b ae a8 	movsd  xmm0,QWORD PTR [rip+0xa8ae0b]        # 1468e78
  9de06c:	00 
  9de06d:	48 89 c7             	mov    rdi,rax
  9de070:	e8 8f 79 5a 00       	call   f85a04
  9de075:	b8 01 00 00 00       	mov    eax,0x1
  9de07a:	48 83 c4 48          	add    rsp,0x48
  9de07e:	5b                   	pop    rbx
  9de07f:	c9                   	leave
  9de080:	c3                   	ret
