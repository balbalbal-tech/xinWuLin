  b3c654:	55                   	push   rbp
  b3c655:	48 89 e5             	mov    rbp,rsp
  b3c658:	53                   	push   rbx
  b3c659:	48 81 ec 98 00 00 00 	sub    rsp,0x98
  b3c660:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  b3c667:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  b3c66e:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  b3c675:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3c67c:	48 89 d6             	mov    rsi,rdx
  b3c67f:	48 89 c7             	mov    rdi,rax
  b3c682:	e8 61 01 00 00       	call   b3c7e8
  b3c687:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  b3c68e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3c695:	48 89 c7             	mov    rdi,rax
  b3c698:	e8 fd 00 00 00       	call   b3c79a
  b3c69d:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  b3c6a1:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  b3c6a5:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  b3c6ac:	48 89 d6             	mov    rsi,rdx
  b3c6af:	48 89 c7             	mov    rdi,rax
  b3c6b2:	e8 fd 99 ff ff       	call   b360b4
  b3c6b7:	84 c0                	test   al,al
  b3c6b9:	75 41                	jne    b3c6fc
  b3c6bb:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  b3c6c2:	48 89 c7             	mov    rdi,rax
  b3c6c5:	e8 5e 01 00 00       	call   b3c828
  b3c6ca:	48 89 c3             	mov    rbx,rax
  b3c6cd:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3c6d4:	48 89 c7             	mov    rdi,rax
  b3c6d7:	e8 32 01 00 00       	call   b3c80e
  b3c6dc:	88 45 8f             	mov    BYTE PTR [rbp-0x71],al
  b3c6df:	48 8b 8d 60 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa0]
  b3c6e6:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  b3c6ea:	48 89 da             	mov    rdx,rbx
  b3c6ed:	48 89 ce             	mov    rsi,rcx
  b3c6f0:	48 89 c7             	mov    rdi,rax
  b3c6f3:	e8 b0 0c 92 ff       	call   45d3a8
  b3c6f8:	84 c0                	test   al,al
  b3c6fa:	74 07                	je     b3c703
  b3c6fc:	b8 01 00 00 00       	mov    eax,0x1
  b3c701:	eb 05                	jmp    b3c708
  b3c703:	b8 00 00 00 00       	mov    eax,0x0
  b3c708:	84 c0                	test   al,al
  b3c70a:	74 4a                	je     b3c756
  b3c70c:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b3c710:	48 89 c7             	mov    rdi,rax
  b3c713:	e8 4c fe ff ff       	call   b3c564
  b3c718:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  b3c71c:	48 8b 8d 60 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa0]
  b3c723:	48 8d 45 90          	lea    rax,[rbp-0x70]
  b3c727:	48 89 ce             	mov    rsi,rcx
  b3c72a:	48 89 c7             	mov    rdi,rax
  b3c72d:	e8 0c 01 00 00       	call   b3c83e
  b3c732:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  b3c736:	48 8b 8d 70 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x90]
  b3c73d:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3c744:	48 89 ce             	mov    rsi,rcx
  b3c747:	48 89 c7             	mov    rdi,rax
  b3c74a:	e8 3b 01 00 00       	call   b3c88a
  b3c74f:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  b3c756:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  b3c75d:	48 89 c7             	mov    rdi,rax
  b3c760:	e8 c3 00 00 00       	call   b3c828
  b3c765:	48 83 c0 04          	add    rax,0x4
  b3c769:	48 81 c4 98 00 00 00 	add    rsp,0x98
  b3c770:	5b                   	pop    rbx
  b3c771:	c9                   	leave
  b3c772:	c3                   	ret
