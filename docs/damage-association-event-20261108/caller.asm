  94f60e:	0f be 95 80 fe ff ff 	movsx  edx,BYTE PTR [rbp-0x180]
  94f615:	0f b7 9d 84 fe ff ff 	movzx  ebx,WORD PTR [rbp-0x17c]
  94f61c:	48 8b 75 90          	mov    rsi,QWORD PTR [rbp-0x70]
  94f620:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  94f627:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94f62e:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  94f635:	ff
  94f636:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  94f63d:	41 b9 0a 00 00 00    	mov    r9d,0xa
  94f643:	49 89 f0             	mov    r8,rsi
  94f646:	89 de                	mov    esi,ebx
  94f648:	48 89 c7             	mov    rdi,rax
  94f64b:	e8 62 0d b9 ff       	call   4e03b2
  94f650:	b8 01 00 00 00       	mov    eax,0x1
  94f655:	48 81 c4 90 01 00 00 	add    rsp,0x190
  94f65c:	5b                   	pop    rbx
  94f65d:	41 5c                	pop    r12
  94f65f:	c9                   	leave
  94f660:	c3                   	ret
