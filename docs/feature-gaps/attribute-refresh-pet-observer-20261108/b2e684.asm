  b2e684:	55                   	push   rbp
  b2e685:	48 89 e5             	mov    rbp,rsp
  b2e688:	53                   	push   rbx
  b2e689:	48 83 ec 38          	sub    rsp,0x38
  b2e68d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  b2e691:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  b2e694:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  b2e697:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  b2e69a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e69e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  b2e6a2:	48 85 c0             	test   rax,rax
  b2e6a5:	0f 84 5b 01 00 00    	je     b2e806
  b2e6ab:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  b2e6b2:	e9 3a 01 00 00       	jmp    b2e7f1
  b2e6b7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e6bb:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  b2e6bf:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2e6c2:	48 63 d0             	movsxd rdx,eax
  b2e6c5:	48 89 d0             	mov    rax,rdx
  b2e6c8:	48 01 c0             	add    rax,rax
  b2e6cb:	48 01 d0             	add    rax,rdx
  b2e6ce:	48 c1 e0 03          	shl    rax,0x3
  b2e6d2:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b2e6d6:	8b 10                	mov    edx,DWORD PTR [rax]
  b2e6d8:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  b2e6db:	39 c2                	cmp    edx,eax
  b2e6dd:	0f 85 0a 01 00 00    	jne    b2e7ed
  b2e6e3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e6e7:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  b2e6eb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2e6ee:	48 63 d0             	movsxd rdx,eax
  b2e6f1:	48 89 d0             	mov    rax,rdx
  b2e6f4:	48 01 c0             	add    rax,rax
  b2e6f7:	48 01 d0             	add    rax,rdx
  b2e6fa:	48 c1 e0 03          	shl    rax,0x3
  b2e6fe:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b2e702:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  b2e706:	48 85 c0             	test   rax,rax
  b2e709:	0f 84 de 00 00 00    	je     b2e7ed
  b2e70f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e713:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  b2e717:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2e71a:	48 63 d0             	movsxd rdx,eax
  b2e71d:	48 89 d0             	mov    rax,rdx
  b2e720:	48 01 c0             	add    rax,rax
  b2e723:	48 01 d0             	add    rax,rdx
  b2e726:	48 c1 e0 03          	shl    rax,0x3
  b2e72a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b2e72e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  b2e732:	83 e0 01             	and    eax,0x1
  b2e735:	84 c0                	test   al,al
  b2e737:	74 5d                	je     b2e796
  b2e739:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e73d:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  b2e741:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2e744:	48 63 d0             	movsxd rdx,eax
  b2e747:	48 89 d0             	mov    rax,rdx
  b2e74a:	48 01 c0             	add    rax,rax
  b2e74d:	48 01 d0             	add    rax,rdx
  b2e750:	48 c1 e0 03          	shl    rax,0x3
  b2e754:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b2e758:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  b2e75c:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  b2e760:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  b2e763:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e767:	48 8b 58 08          	mov    rbx,QWORD PTR [rax+0x8]
  b2e76b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2e76e:	48 63 d0             	movsxd rdx,eax
  b2e771:	48 89 d0             	mov    rax,rdx
  b2e774:	48 01 c0             	add    rax,rax
  b2e777:	48 01 d0             	add    rax,rdx
  b2e77a:	48 c1 e0 03          	shl    rax,0x3
  b2e77e:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  b2e782:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  b2e786:	48 83 e8 01          	sub    rax,0x1
  b2e78a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b2e78e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b2e791:	48 89 c1             	mov    rcx,rax
  b2e794:	eb 23                	jmp    b2e7b9
  b2e796:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e79a:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  b2e79e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2e7a1:	48 63 d0             	movsxd rdx,eax
  b2e7a4:	48 89 d0             	mov    rax,rdx
  b2e7a7:	48 01 c0             	add    rax,rax
  b2e7aa:	48 01 d0             	add    rax,rdx
  b2e7ad:	48 c1 e0 03          	shl    rax,0x3
  b2e7b1:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b2e7b5:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  b2e7b9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e7bd:	48 8b 58 08          	mov    rbx,QWORD PTR [rax+0x8]
  b2e7c1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2e7c4:	48 63 d0             	movsxd rdx,eax
  b2e7c7:	48 89 d0             	mov    rax,rdx
  b2e7ca:	48 01 c0             	add    rax,rax
  b2e7cd:	48 01 d0             	add    rax,rdx
  b2e7d0:	48 c1 e0 03          	shl    rax,0x3
  b2e7d4:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  b2e7d8:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  b2e7dc:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  b2e7e0:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  b2e7e3:	8b 5d d0             	mov    ebx,DWORD PTR [rbp-0x30]
  b2e7e6:	89 de                	mov    esi,ebx
  b2e7e8:	48 89 c7             	mov    rdi,rax
  b2e7eb:	ff d1                	call   rcx
  b2e7ed:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  b2e7f1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2e7f5:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  b2e7f8:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  b2e7fb:	0f 9f c0             	setg   al
  b2e7fe:	84 c0                	test   al,al
  b2e800:	0f 85 b1 fe ff ff    	jne    b2e6b7
  b2e806:	48 83 c4 38          	add    rsp,0x38
  b2e80a:	5b                   	pop    rbx
  b2e80b:	c9                   	leave
  b2e80c:	c3                   	ret
