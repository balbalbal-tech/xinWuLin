  606ee2:	55                   	push   rbp
  606ee3:	48 89 e5             	mov    rbp,rsp
  606ee6:	53                   	push   rbx
  606ee7:	48 83 ec 48          	sub    rsp,0x48
  606eeb:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  606eef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  606ef3:	be 01 00 00 00       	mov    esi,0x1
  606ef8:	48 89 c7             	mov    rdi,rax
  606efb:	e8 58 70 00 00       	call   60df58
  606f00:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  606f07:	00
  606f08:	e9 a2 00 00 00       	jmp    606faf
  606f0d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f11:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  606f15:	84 c0                	test   al,al
  606f17:	74 6c                	je     606f85
  606f19:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f1d:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  606f21:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f25:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  606f28:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f2c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  606f2f:	89 c1                	mov    ecx,eax
  606f31:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f35:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  606f39:	0f be d0             	movsx  edx,al
  606f3c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f40:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  606f44:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  606f48:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  606f4f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  606f56:	00
  606f57:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  606f5e:	00 00
  606f60:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  606f67:	41 89 f1             	mov    r9d,esi
  606f6a:	41 89 c8             	mov    r8d,ecx
  606f6d:	89 d1                	mov    ecx,edx
  606f6f:	48 89 da             	mov    rdx,rbx
  606f72:	48 89 c6             	mov    rsi,rax
  606f75:	48 8b 05 6c 5a 88 01 	mov    rax,QWORD PTR [rip+0x1885a6c]        # 1e8c9e8
  606f7c:	48 8d 78 38          	lea    rdi,[rax+0x38]
  606f80:	e8 79 9c 10 00       	call   710bfe
  606f85:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f89:	48 89 c7             	mov    rdi,rax
  606f8c:	e8 b3 b3 ee ff       	call   4f2344
  606f91:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  606f96:	74 17                	je     606faf
  606f98:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f9c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  606f9f:	48 83 c0 08          	add    rax,0x8
  606fa3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  606fa6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  606faa:	48 89 d7             	mov    rdi,rdx
  606fad:	ff d0                	call   rax
  606faf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  606fb3:	48 05 c8 0a 00 00    	add    rax,0xac8
  606fb9:	48 89 c7             	mov    rdi,rax
  606fbc:	e8 e7 b3 ee ff       	call   4f23a8
  606fc1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  606fc5:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  606fca:	0f 95 c0             	setne  al
  606fcd:	84 c0                	test   al,al
  606fcf:	0f 85 38 ff ff ff    	jne    606f0d
  606fd5:	e9 a2 00 00 00       	jmp    60707c
  606fda:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606fde:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  606fe2:	84 c0                	test   al,al
  606fe4:	74 6c                	je     607052
  606fe6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606fea:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  606fee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606ff2:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  606ff5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606ff9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  606ffc:	89 c1                	mov    ecx,eax
  606ffe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  607002:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  607006:	0f be d0             	movsx  edx,al
  607009:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60700d:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  607011:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607015:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60701c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  607023:	00
  607024:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60702b:	00 00
  60702d:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  607034:	41 89 f1             	mov    r9d,esi
  607037:	41 89 c8             	mov    r8d,ecx
  60703a:	89 d1                	mov    ecx,edx
  60703c:	48 89 da             	mov    rdx,rbx
  60703f:	48 89 c6             	mov    rsi,rax
  607042:	48 8b 05 9f 59 88 01 	mov    rax,QWORD PTR [rip+0x188599f]        # 1e8c9e8
  607049:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60704d:	e8 ac 9b 10 00       	call   710bfe
  607052:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  607056:	48 89 c7             	mov    rdi,rax
  607059:	e8 e6 b2 ee ff       	call   4f2344
  60705e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  607063:	74 17                	je     60707c
  607065:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  607069:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60706c:	48 83 c0 08          	add    rax,0x8
  607070:	48 8b 00             	mov    rax,QWORD PTR [rax]
  607073:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  607077:	48 89 d7             	mov    rdi,rdx
  60707a:	ff d0                	call   rax
  60707c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607080:	48 05 58 0b 00 00    	add    rax,0xb58
  607086:	48 89 c7             	mov    rdi,rax
  607089:	e8 1a b3 ee ff       	call   4f23a8
  60708e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  607092:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  607097:	0f 95 c0             	setne  al
  60709a:	84 c0                	test   al,al
  60709c:	0f 85 38 ff ff ff    	jne    606fda
  6070a2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6070a6:	ba cc 07 00 00       	mov    edx,0x7cc
  6070ab:	be 00 00 00 00       	mov    esi,0x0
  6070b0:	48 89 c7             	mov    rdi,rax
  6070b3:	e8 b0 41 e4 ff       	call   44b268
  6070b8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6070bc:	c7 80 f8 02 00 00 0a 	mov    DWORD PTR [rax+0x2f8],0xa
  6070c3:	00 00 00
  6070c6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6070ca:	48 05 88 0b 00 00    	add    rax,0xb88
  6070d0:	48 89 c7             	mov    rdi,rax
  6070d3:	e8 4e c9 ee ff       	call   4f3a26
  6070d8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6070dc:	48 05 b8 0b 00 00    	add    rax,0xbb8
  6070e2:	48 89 c7             	mov    rdi,rax
  6070e5:	e8 3c c9 ee ff       	call   4f3a26
  6070ea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6070ee:	48 05 d0 07 00 00    	add    rax,0x7d0
  6070f4:	48 89 c7             	mov    rdi,rax
  6070f7:	e8 2a c9 ee ff       	call   4f3a26
  6070fc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607100:	48 05 00 08 00 00    	add    rax,0x800
  607106:	48 89 c7             	mov    rdi,rax
  607109:	e8 18 c9 ee ff       	call   4f3a26
  60710e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607112:	48 05 30 08 00 00    	add    rax,0x830
  607118:	48 89 c7             	mov    rdi,rax
  60711b:	e8 06 c9 ee ff       	call   4f3a26
  607120:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607124:	48 05 60 08 00 00    	add    rax,0x860
  60712a:	48 89 c7             	mov    rdi,rax
  60712d:	e8 f4 c8 ee ff       	call   4f3a26
  607132:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607136:	48 05 90 08 00 00    	add    rax,0x890
  60713c:	48 89 c7             	mov    rdi,rax
  60713f:	e8 8a d9 ee ff       	call   4f4ace
  607144:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607148:	48 05 a0 08 00 00    	add    rax,0x8a0
  60714e:	48 89 c7             	mov    rdi,rax
  607151:	e8 de de ee ff       	call   4f5034
  607156:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60715a:	48 05 b8 08 00 00    	add    rax,0x8b8
  607160:	48 89 c7             	mov    rdi,rax
  607163:	e8 cc de ee ff       	call   4f5034
  607168:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60716c:	48 05 d0 08 00 00    	add    rax,0x8d0
  607172:	48 89 c7             	mov    rdi,rax
  607175:	e8 ba de ee ff       	call   4f5034
  60717a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60717e:	48 05 e8 08 00 00    	add    rax,0x8e8
  607184:	48 89 c7             	mov    rdi,rax
  607187:	e8 b4 fc 00 00       	call   616e40
  60718c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607190:	48 05 00 09 00 00    	add    rax,0x900
  607196:	48 89 c7             	mov    rdi,rax
  607199:	e8 c6 fc 00 00       	call   616e64
  60719e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6071a2:	48 05 30 09 00 00    	add    rax,0x930
  6071a8:	48 89 c7             	mov    rdi,rax
  6071ab:	e8 ce fc 00 00       	call   616e7e
  6071b0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6071b4:	48 05 60 09 00 00    	add    rax,0x960
  6071ba:	48 89 c7             	mov    rdi,rax
  6071bd:	e8 bc fc 00 00       	call   616e7e
  6071c2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6071c6:	48 05 90 09 00 00    	add    rax,0x990
  6071cc:	48 89 c7             	mov    rdi,rax
  6071cf:	e8 aa fc 00 00       	call   616e7e
  6071d4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6071d8:	c7 80 c0 09 00 00 00 	mov    DWORD PTR [rax+0x9c0],0x0
  6071df:	00 00 00
  6071e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6071e6:	c7 80 c4 09 00 00 00 	mov    DWORD PTR [rax+0x9c4],0x0
  6071ed:	00 00 00
  6071f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6071f4:	48 05 c8 09 00 00    	add    rax,0x9c8
  6071fa:	ba 04 00 00 00       	mov    edx,0x4
  6071ff:	be 00 00 00 00       	mov    esi,0x0
  607204:	48 89 c7             	mov    rdi,rax
  607207:	e8 5c 40 e4 ff       	call   44b268
  60720c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607210:	48 05 18 0c 00 00    	add    rax,0xc18
  607216:	ba 40 00 00 00       	mov    edx,0x40
  60721b:	be 00 00 00 00       	mov    esi,0x0
  607220:	48 89 c7             	mov    rdi,rax
  607223:	e8 40 40 e4 ff       	call   44b268
  607228:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60722c:	48 05 58 0c 00 00    	add    rax,0xc58
  607232:	ba 50 00 00 00       	mov    edx,0x50
  607237:	be 00 00 00 00       	mov    esi,0x0
  60723c:	48 89 c7             	mov    rdi,rax
  60723f:	e8 24 40 e4 ff       	call   44b268
  607244:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607248:	48 05 a8 0c 00 00    	add    rax,0xca8
  60724e:	ba 2c 00 00 00       	mov    edx,0x2c
  607253:	be 00 00 00 00       	mov    esi,0x0
  607258:	48 89 c7             	mov    rdi,rax
  60725b:	e8 08 40 e4 ff       	call   44b268
  607260:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607264:	48 05 28 0b 00 00    	add    rax,0xb28
  60726a:	ba 28 00 00 00       	mov    edx,0x28
  60726f:	be 00 00 00 00       	mov    esi,0x0
  607274:	48 89 c7             	mov    rdi,rax
  607277:	e8 ec 3f e4 ff       	call   44b268
  60727c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607280:	c7 80 50 0b 00 00 00 	mov    DWORD PTR [rax+0xb50],0x0
  607287:	00 00 00
  60728a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60728e:	c7 80 54 0b 00 00 f6 	mov    DWORD PTR [rax+0xb54],0xfffffff6
  607295:	ff ff ff
  607298:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60729c:	48 05 30 0a 00 00    	add    rax,0xa30
  6072a2:	48 89 c7             	mov    rdi,rax
  6072a5:	e8 ee fb 00 00       	call   616e98
  6072aa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6072ae:	48 05 d0 09 00 00    	add    rax,0x9d0
  6072b4:	48 89 c7             	mov    rdi,rax
  6072b7:	e8 6a fb 00 00       	call   616e26
  6072bc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6072c0:	48 05 00 0a 00 00    	add    rax,0xa00
  6072c6:	48 89 c7             	mov    rdi,rax
  6072c9:	e8 58 fb 00 00       	call   616e26
  6072ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6072d2:	c6 80 d4 0c 00 00 01 	mov    BYTE PTR [rax+0xcd4],0x1
  6072d9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6072dd:	c7 80 60 0a 00 00 ff 	mov    DWORD PTR [rax+0xa60],0xffffffff
  6072e4:	ff ff ff
  6072e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6072eb:	c7 80 64 0a 00 00 00 	mov    DWORD PTR [rax+0xa64],0x0
  6072f2:	00 00 00
  6072f5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6072f9:	c7 80 68 0a 00 00 00 	mov    DWORD PTR [rax+0xa68],0x0
  607300:	00 00 00
  607303:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  607307:	48 05 70 0a 00 00    	add    rax,0xa70
  60730d:	48 89 c7             	mov    rdi,rax
  607310:	e8 65 ff 50 00       	call   b1727a
  607315:	48 83 c4 48          	add    rsp,0x48
  607319:	5b                   	pop    rbx
  60731a:	c9                   	leave
  60731b:	c3                   	ret
