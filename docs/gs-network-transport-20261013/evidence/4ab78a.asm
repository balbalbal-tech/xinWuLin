Disassembly of section .text:

00000000004ab78a:
  4ab78a:	55                   	push   rbp
  4ab78b:	48 89 e5             	mov    rbp,rsp
  4ab78e:	53                   	push   rbx
  4ab78f:	48 83 ec 58          	sub    rsp,0x58
  4ab793:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ab797:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ab79a:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ab79e:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  4ab7a2:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4ab7a9:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4ab7b0:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4ab7b7:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab7be:	00 
  4ab7bf:	c7 45 ec ff ff ff ff 	mov    DWORD PTR [rbp-0x14],0xffffffff
  4ab7c6:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  4ab7ca:	0f 8e 2c 01 00 00    	jle    4ab8fc
  4ab7d0:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  4ab7d5:	0f 84 21 01 00 00    	je     4ab8fc
  4ab7db:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4ab7e0:	0f 84 16 01 00 00    	je     4ab8fc
  4ab7e6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab7ea:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab7ec:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4ab7ef:	0f 8f 07 01 00 00    	jg     4ab8fc
  4ab7f5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab7f9:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab7fb:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4ab7fe:	0f 84 f1 00 00 00    	je     4ab8f5
  4ab804:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab808:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4ab80b:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4ab80e:	e9 c8 00 00 00       	jmp    4ab8db
  4ab813:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab817:	8b 78 1c             	mov    edi,DWORD PTR [rax+0x1c]
  4ab81a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab81e:	8b 48 18             	mov    ecx,DWORD PTR [rax+0x18]
  4ab821:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab825:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  4ab828:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab82c:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  4ab82f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab833:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4ab836:	44 8b 45 ec          	mov    r8d,DWORD PTR [rbp-0x14]
  4ab83a:	48 8d 75 d8          	lea    rsi,[rbp-0x28]
  4ab83e:	48 89 34 24          	mov    QWORD PTR [rsp],rsi
  4ab842:	45 89 c1             	mov    r9d,r8d
  4ab845:	41 89 f8             	mov    r8d,edi
  4ab848:	89 de                	mov    esi,ebx
  4ab84a:	89 c7                	mov    edi,eax
  4ab84c:	e8 95 fc ff ff       	call   4ab4e6
  4ab851:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4ab854:	83 7d e4 fe          	cmp    DWORD PTR [rbp-0x1c],0xfffffffe
  4ab858:	0f 84 93 00 00 00    	je     4ab8f1
  4ab85e:	83 7d e4 01          	cmp    DWORD PTR [rbp-0x1c],0x1
  4ab862:	0f 85 94 00 00 00    	jne    4ab8fc
  4ab868:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab86c:	48 85 c0             	test   rax,rax
  4ab86f:	74 15                	je     4ab886
  4ab871:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab875:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  4ab878:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab87c:	89 d6                	mov    esi,edx
  4ab87e:	48 89 c7             	mov    rdi,rax
  4ab881:	e8 1e 08 00 00       	call   4ac0a4
  4ab886:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab88a:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab88c:	48 98                	cdqe
  4ab88e:	48 c1 e0 04          	shl    rax,0x4
  4ab892:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab896:	c7 00 00 00 80 00    	mov    DWORD PTR [rax],0x800000
  4ab89c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8a0:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab8a2:	48 98                	cdqe
  4ab8a4:	48 c1 e0 04          	shl    rax,0x4
  4ab8a8:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab8ac:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ab8b0:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4ab8b4:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab8bb:	00 
  4ab8bc:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4ab8c0:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8c4:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab8c6:	8d 50 01             	lea    edx,[rax+0x1]
  4ab8c9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8cd:	89 10                	mov    DWORD PTR [rax],edx
  4ab8cf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab8d3:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4ab8d6:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  4ab8d9:	7e 19                	jle    4ab8f4
  4ab8db:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8df:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab8e1:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4ab8e4:	0f 9c c0             	setl   al
  4ab8e7:	84 c0                	test   al,al
  4ab8e9:	0f 85 24 ff ff ff    	jne    4ab813
  4ab8ef:	eb 04                	jmp    4ab8f5
  4ab8f1:	90                   	nop
  4ab8f2:	eb 01                	jmp    4ab8f5
  4ab8f4:	90                   	nop
  4ab8f5:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  4ab8fc:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4ab900:	0f 85 be 00 00 00    	jne    4ab9c4
  4ab906:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab90a:	48 85 c0             	test   rax,rax
  4ab90d:	0f 84 9e 00 00 00    	je     4ab9b1
  4ab913:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab917:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab91a:	48 83 c0 10          	add    rax,0x10
  4ab91e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab921:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ab925:	48 89 d7             	mov    rdi,rdx
  4ab928:	ff d0                	call   rax
  4ab92a:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab931:	00 
  4ab932:	eb 7d                	jmp    4ab9b1
  4ab934:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab938:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab93a:	8d 50 ff             	lea    edx,[rax-0x1]
  4ab93d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab941:	89 10                	mov    DWORD PTR [rax],edx
  4ab943:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab947:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab949:	48 98                	cdqe
  4ab94b:	48 c1 e0 04          	shl    rax,0x4
  4ab94f:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab953:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  4ab959:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab95d:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab95f:	48 98                	cdqe
  4ab961:	48 c1 e0 04          	shl    rax,0x4
  4ab965:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab969:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4ab96d:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ab971:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab975:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab977:	48 98                	cdqe
  4ab979:	48 c1 e0 04          	shl    rax,0x4
  4ab97d:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab981:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4ab988:	00 
  4ab989:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab98d:	48 85 c0             	test   rax,rax
  4ab990:	74 1f                	je     4ab9b1
  4ab992:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab996:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab999:	48 83 c0 10          	add    rax,0x10
  4ab99d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab9a0:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ab9a4:	48 89 d7             	mov    rdi,rdx
  4ab9a7:	ff d0                	call   rax
  4ab9a9:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab9b0:	00 
  4ab9b1:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  4ab9b5:	0f 95 c0             	setne  al
  4ab9b8:	83 6d e8 01          	sub    DWORD PTR [rbp-0x18],0x1
  4ab9bc:	84 c0                	test   al,al
  4ab9be:	0f 85 70 ff ff ff    	jne    4ab934
  4ab9c4:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  4ab9c7:	48 83 c4 58          	add    rsp,0x58
  4ab9cb:	5b                   	pop    rbx
  4ab9cc:	c9                   	leave
  4ab9cd:	c3                   	ret
