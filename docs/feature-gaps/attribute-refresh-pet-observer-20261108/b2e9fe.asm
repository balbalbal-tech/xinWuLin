  b2e9fe:	55                   	push   rbp
  b2e9ff:	48 89 e5             	mov    rbp,rsp
  b2ea02:	53                   	push   rbx
  b2ea03:	48 83 ec 38          	sub    rsp,0x38
  b2ea07:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  b2ea0b:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  b2ea0e:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  b2ea11:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  b2ea14:	48 8b 05 ad fa 35 01 	mov    rax,QWORD PTR [rip+0x135faad]        # 1e8e4c8
  b2ea1b:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  b2ea22:	89 d6                	mov    esi,edx
  b2ea24:	48 89 c7             	mov    rdi,rax
  b2ea27:	e8 10 65 9a ff       	call   4d4f3c
  b2ea2c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  b2ea30:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  b2ea35:	0f 84 b4 00 00 00    	je     b2eaef
  b2ea3b:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  b2ea42:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  b2ea49:	eb 71                	jmp    b2eabc
  b2ea4b:	48 8b 05 76 fa 35 01 	mov    rax,QWORD PTR [rip+0x135fa76]        # 1e8e4c8
  b2ea52:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  b2ea59:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  b2ea5c:	89 d6                	mov    esi,edx
  b2ea5e:	48 89 c7             	mov    rdi,rax
  b2ea61:	e8 c8 c9 98 ff       	call   4bb42e
  b2ea66:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  b2ea6a:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  b2ea6f:	74 30                	je     b2eaa1
  b2ea71:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2ea75:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  b2ea7b:	83 f8 07             	cmp    eax,0x7
  b2ea7e:	75 21                	jne    b2eaa1
  b2ea80:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2ea84:	8b 98 ec 00 00 00    	mov    ebx,DWORD PTR [rax+0xec]
  b2ea8a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2ea8e:	48 89 c7             	mov    rdi,rax
  b2ea91:	e8 34 b4 98 ff       	call   4b9eca
  b2ea96:	39 c3                	cmp    ebx,eax
  b2ea98:	75 07                	jne    b2eaa1
  b2ea9a:	b8 01 00 00 00       	mov    eax,0x1
  b2ea9f:	eb 05                	jmp    b2eaa6
  b2eaa1:	b8 00 00 00 00       	mov    eax,0x0
  b2eaa6:	84 c0                	test   al,al
  b2eaa8:	74 12                	je     b2eabc
  b2eaaa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2eaae:	48 05 c0 01 00 00    	add    rax,0x1c0
  b2eab4:	48 89 c7             	mov    rdi,rax
  b2eab7:	e8 68 bd ad ff       	call   60a824
  b2eabc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2eac0:	48 89 c7             	mov    rdi,rax
  b2eac3:	e8 02 b4 98 ff       	call   4b9eca
  b2eac8:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  b2eacc:	89 c6                	mov    esi,eax
  b2eace:	48 8b 05 db e5 35 01 	mov    rax,QWORD PTR [rip+0x135e5db]        # 1e8d0b0
  b2ead5:	48 89 c7             	mov    rdi,rax
  b2ead8:	e8 33 7c 00 00       	call   b36710
  b2eadd:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  b2eae0:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  b2eae4:	0f 9f c0             	setg   al
  b2eae7:	84 c0                	test   al,al
  b2eae9:	0f 85 5c ff ff ff    	jne    b2ea4b
  b2eaef:	48 83 c4 38          	add    rsp,0x38
  b2eaf3:	5b                   	pop    rbx
  b2eaf4:	c9                   	leave
  b2eaf5:	c3                   	ret
