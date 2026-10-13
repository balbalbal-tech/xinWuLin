
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006681d8:
  6681d8:	55                   	push   rbp
  6681d9:	48 89 e5             	mov    rbp,rsp
  6681dc:	48 83 ec 30          	sub    rsp,0x30
  6681e0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6681e4:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6681e7:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  6681eb:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  6681ee:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6681f2:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6681f6:	48 8b 05 cb 62 82 01 	mov    rax,QWORD PTR [rip+0x18262cb]        # 1e8e4c8
  6681fd:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  668204:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  668207:	89 d6                	mov    esi,edx
  668209:	48 89 c7             	mov    rdi,rax
  66820c:	e8 2b cd e6 ff       	call   4d4f3c
  668211:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  668215:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66821a:	0f 84 ae 00 00 00    	je     6682ce
  668220:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  668224:	48 05 38 68 00 00    	add    rax,0x6838
  66822a:	48 89 c7             	mov    rdi,rax
  66822d:	e8 ea 1e 44 00       	call   aaa11c
  668232:	85 c0                	test   eax,eax
  668234:	0f 95 c0             	setne  al
  668237:	84 c0                	test   al,al
  668239:	0f 85 8e 00 00 00    	jne    6682cd
  66823f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  668243:	0f b7 40 01          	movzx  eax,WORD PTR [rax+0x1]
  668247:	0f bf d0             	movsx  edx,ax
  66824a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66824e:	be 00 00 00 00       	mov    esi,0x0
  668253:	48 89 c7             	mov    rdi,rax
  668256:	e8 83 93 e7 ff       	call   4e15de
  66825b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66825f:	0f b7 40 03          	movzx  eax,WORD PTR [rax+0x3]
  668263:	0f bf d0             	movsx  edx,ax
  668266:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66826a:	be 01 00 00 00       	mov    esi,0x1
  66826f:	48 89 c7             	mov    rdi,rax
  668272:	e8 67 93 e7 ff       	call   4e15de
  668277:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66827b:	0f b7 40 05          	movzx  eax,WORD PTR [rax+0x5]
  66827f:	0f bf d0             	movsx  edx,ax
  668282:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  668286:	be 02 00 00 00       	mov    esi,0x2
  66828b:	48 89 c7             	mov    rdi,rax
  66828e:	e8 4b 93 e7 ff       	call   4e15de
  668293:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  668297:	0f b7 40 07          	movzx  eax,WORD PTR [rax+0x7]
  66829b:	0f bf d0             	movsx  edx,ax
  66829e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6682a2:	be 03 00 00 00       	mov    esi,0x3
  6682a7:	48 89 c7             	mov    rdi,rax
  6682aa:	e8 2f 93 e7 ff       	call   4e15de
  6682af:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6682b3:	0f b7 40 09          	movzx  eax,WORD PTR [rax+0x9]
  6682b7:	0f bf d0             	movsx  edx,ax
  6682ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6682be:	be 04 00 00 00       	mov    esi,0x4
  6682c3:	48 89 c7             	mov    rdi,rax
  6682c6:	e8 13 93 e7 ff       	call   4e15de
  6682cb:	eb 01                	jmp    6682ce
  6682cd:	90                   	nop
  6682ce:	c9                   	leave
  6682cf:	c3                   	ret
