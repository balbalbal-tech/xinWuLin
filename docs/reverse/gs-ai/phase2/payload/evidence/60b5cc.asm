
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000060b5cc:
  60b5cc:	55                   	push   rbp
  60b5cd:	48 89 e5             	mov    rbp,rsp
  60b5d0:	53                   	push   rbx
  60b5d1:	48 83 ec 48          	sub    rsp,0x48
  60b5d5:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  60b5d9:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  60b5dc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b5e0:	48 8d 90 98 0a 00 00 	lea    rdx,[rax+0xa98]
  60b5e7:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b5ea:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b5ee:	89 ce                	mov    esi,ecx
  60b5f0:	48 89 c7             	mov    rdi,rax
  60b5f3:	e8 08 14 00 00       	call   60ca00
  60b5f8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60b5fc:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60b601:	75 0a                	jne    60b60d
  60b603:	b8 00 00 00 00       	mov    eax,0x0
  60b608:	e9 d3 00 00 00       	jmp    60b6e0
  60b60d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60b611:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60b614:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  60b617:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  60b61e:	00 
  60b61f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b623:	48 8d 90 98 0a 00 00 	lea    rdx,[rax+0xa98]
  60b62a:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b62d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b631:	89 ce                	mov    esi,ecx
  60b633:	48 89 c7             	mov    rdi,rax
  60b636:	e8 5f 14 00 00       	call   60ca9a
  60b63b:	85 c0                	test   eax,eax
  60b63d:	0f 95 c0             	setne  al
  60b640:	84 c0                	test   al,al
  60b642:	0f 84 93 00 00 00    	je     60b6db
  60b648:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b64c:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b653:	48 89 c7             	mov    rdi,rax
  60b656:	e8 93 e8 ea ff       	call   4b9eee
  60b65b:	85 c0                	test   eax,eax
  60b65d:	74 15                	je     60b674
  60b65f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b663:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b66a:	48 89 c7             	mov    rdi,rax
  60b66d:	e8 22 45 ff ff       	call   5ffb94
  60b672:	eb 13                	jmp    60b687
  60b674:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b678:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b67f:	48 89 c7             	mov    rdi,rax
  60b682:	e8 75 30 fc ff       	call   5ce6fc
  60b687:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60b68b:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60b690:	74 42                	je     60b6d4
  60b692:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b696:	48 8b b0 90 0a 00 00 	mov    rsi,QWORD PTR [rax+0xa90]
  60b69d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b6a1:	48 8b 88 90 0a 00 00 	mov    rcx,QWORD PTR [rax+0xa90]
  60b6a8:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  60b6ab:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  60b6ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b6b2:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  60b6b9:	ff 
  60b6ba:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  60b6c1:	41 b9 03 00 00 00    	mov    r9d,0x3
  60b6c7:	49 89 f0             	mov    r8,rsi
  60b6ca:	89 de                	mov    esi,ebx
  60b6cc:	48 89 c7             	mov    rdi,rax
  60b6cf:	e8 de 4c ed ff       	call   4e03b2
  60b6d4:	b8 01 00 00 00       	mov    eax,0x1
  60b6d9:	eb 05                	jmp    60b6e0
  60b6db:	b8 00 00 00 00       	mov    eax,0x0
  60b6e0:	48 83 c4 48          	add    rsp,0x48
  60b6e4:	5b                   	pop    rbx
  60b6e5:	c9                   	leave
  60b6e6:	c3                   	ret
