  60df58:	55                   	push   rbp
  60df59:	48 89 e5             	mov    rbp,rsp
  60df5c:	53                   	push   rbx
  60df5d:	48 83 ec 48          	sub    rsp,0x48
  60df61:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  60df65:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  60df68:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  60df6f:	00
  60df70:	e9 a8 00 00 00       	jmp    60e01d
  60df75:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  60df79:	75 78                	jne    60dff3
  60df7b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60df7f:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60df83:	84 c0                	test   al,al
  60df85:	74 6c                	je     60dff3
  60df87:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60df8b:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60df8f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60df93:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60df96:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60df9a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60df9d:	89 c1                	mov    ecx,eax
  60df9f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60dfa3:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60dfa7:	0f be d0             	movsx  edx,al
  60dfaa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60dfae:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60dfb2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60dfb6:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60dfbd:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60dfc4:	00
  60dfc5:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60dfcc:	00 00
  60dfce:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60dfd5:	41 89 f1             	mov    r9d,esi
  60dfd8:	41 89 c8             	mov    r8d,ecx
  60dfdb:	89 d1                	mov    ecx,edx
  60dfdd:	48 89 da             	mov    rdx,rbx
  60dfe0:	48 89 c6             	mov    rsi,rax
  60dfe3:	48 8b 05 fe e9 87 01 	mov    rax,QWORD PTR [rip+0x187e9fe]        # 1e8c9e8
  60dfea:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60dfee:	e8 0b 2c 10 00       	call   710bfe
  60dff3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60dff7:	48 89 c7             	mov    rdi,rax
  60dffa:	e8 45 43 ee ff       	call   4f2344
  60dfff:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60e004:	74 17                	je     60e01d
  60e006:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60e00a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60e00d:	48 83 c0 08          	add    rax,0x8
  60e011:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60e014:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  60e018:	48 89 d7             	mov    rdi,rdx
  60e01b:	ff d0                	call   rax
  60e01d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60e021:	48 05 98 0a 00 00    	add    rax,0xa98
  60e027:	48 89 c7             	mov    rdi,rax
  60e02a:	e8 79 43 ee ff       	call   4f23a8
  60e02f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60e033:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60e038:	0f 95 c0             	setne  al
  60e03b:	84 c0                	test   al,al
  60e03d:	0f 85 32 ff ff ff    	jne    60df75
  60e043:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60e047:	48 05 e8 0b 00 00    	add    rax,0xbe8
  60e04d:	48 89 c7             	mov    rdi,rax
  60e050:	e8 1d 91 00 00       	call   617172
  60e055:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60e059:	48 05 88 0b 00 00    	add    rax,0xb88
  60e05f:	48 89 c7             	mov    rdi,rax
  60e062:	e8 bf 59 ee ff       	call   4f3a26
  60e067:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60e06b:	48 05 b8 0b 00 00    	add    rax,0xbb8
  60e071:	48 89 c7             	mov    rdi,rax
  60e074:	e8 ad 59 ee ff       	call   4f3a26
  60e079:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60e07d:	48 05 00 09 00 00    	add    rax,0x900
  60e083:	48 89 c7             	mov    rdi,rax
  60e086:	e8 d9 8d 00 00       	call   616e64
  60e08b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60e08f:	48 05 d8 0c 00 00    	add    rax,0xcd8
  60e095:	48 89 c7             	mov    rdi,rax
  60e098:	e8 ef 90 00 00       	call   61718c
  60e09d:	48 83 c4 48          	add    rsp,0x48
  60e0a1:	5b                   	pop    rbx
  60e0a2:	c9                   	leave
  60e0a3:	c3                   	ret
