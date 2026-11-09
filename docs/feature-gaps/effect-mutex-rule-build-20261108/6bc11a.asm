  6bc11a:	55                   	push   rbp
  6bc11b:	48 89 e5             	mov    rbp,rsp
  6bc11e:	48 83 ec 40          	sub    rsp,0x40
  6bc122:	48 89 7d e0          	mov    QWORD PTR [rbp-0x20],rdi
  6bc126:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  6bc12a:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  6bc12e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  6bc132:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6bc136:	48 89 d6             	mov    rsi,rdx
  6bc139:	48 89 c7             	mov    rdi,rax
  6bc13c:	e8 d1 f7 e3 ff       	call   4fb912
  6bc141:	48 c1 f8 02          	sar    rax,0x2
  6bc145:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6bc149:	e9 cd 00 00 00       	jmp    6bc21b
  6bc14e:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc152:	48 89 c7             	mov    rdi,rax
  6bc155:	e8 dc f6 e3 ff       	call   4fb836
  6bc15a:	8b 10                	mov    edx,DWORD PTR [rax]
  6bc15c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6bc160:	8b 00                	mov    eax,DWORD PTR [rax]
  6bc162:	39 c2                	cmp    edx,eax
  6bc164:	0f 94 c0             	sete   al
  6bc167:	84 c0                	test   al,al
  6bc169:	74 09                	je     6bc174
  6bc16b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bc16f:	e9 72 01 00 00       	jmp    6bc2e6
  6bc174:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc178:	48 89 c7             	mov    rdi,rax
  6bc17b:	e8 70 fe e3 ff       	call   4fbff0
  6bc180:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc184:	48 89 c7             	mov    rdi,rax
  6bc187:	e8 aa f6 e3 ff       	call   4fb836
  6bc18c:	8b 10                	mov    edx,DWORD PTR [rax]
  6bc18e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6bc192:	8b 00                	mov    eax,DWORD PTR [rax]
  6bc194:	39 c2                	cmp    edx,eax
  6bc196:	0f 94 c0             	sete   al
  6bc199:	84 c0                	test   al,al
  6bc19b:	74 09                	je     6bc1a6
  6bc19d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bc1a1:	e9 40 01 00 00       	jmp    6bc2e6
  6bc1a6:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc1aa:	48 89 c7             	mov    rdi,rax
  6bc1ad:	e8 3e fe e3 ff       	call   4fbff0
  6bc1b2:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc1b6:	48 89 c7             	mov    rdi,rax
  6bc1b9:	e8 78 f6 e3 ff       	call   4fb836
  6bc1be:	8b 10                	mov    edx,DWORD PTR [rax]
  6bc1c0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6bc1c4:	8b 00                	mov    eax,DWORD PTR [rax]
  6bc1c6:	39 c2                	cmp    edx,eax
  6bc1c8:	0f 94 c0             	sete   al
  6bc1cb:	84 c0                	test   al,al
  6bc1cd:	74 09                	je     6bc1d8
  6bc1cf:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bc1d3:	e9 0e 01 00 00       	jmp    6bc2e6
  6bc1d8:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc1dc:	48 89 c7             	mov    rdi,rax
  6bc1df:	e8 0c fe e3 ff       	call   4fbff0
  6bc1e4:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc1e8:	48 89 c7             	mov    rdi,rax
  6bc1eb:	e8 46 f6 e3 ff       	call   4fb836
  6bc1f0:	8b 10                	mov    edx,DWORD PTR [rax]
  6bc1f2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6bc1f6:	8b 00                	mov    eax,DWORD PTR [rax]
  6bc1f8:	39 c2                	cmp    edx,eax
  6bc1fa:	0f 94 c0             	sete   al
  6bc1fd:	84 c0                	test   al,al
  6bc1ff:	74 09                	je     6bc20a
  6bc201:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bc205:	e9 dc 00 00 00       	jmp    6bc2e6
  6bc20a:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc20e:	48 89 c7             	mov    rdi,rax
  6bc211:	e8 da fd e3 ff       	call   4fbff0
  6bc216:	48 83 6d f8 01       	sub    QWORD PTR [rbp-0x8],0x1
  6bc21b:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6bc220:	0f 9f c0             	setg   al
  6bc223:	84 c0                	test   al,al
  6bc225:	0f 85 23 ff ff ff    	jne    6bc14e
  6bc22b:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  6bc22f:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6bc233:	48 89 d6             	mov    rsi,rdx
  6bc236:	48 89 c7             	mov    rdi,rax
  6bc239:	e8 d4 f6 e3 ff       	call   4fb912
  6bc23e:	48 83 f8 02          	cmp    rax,0x2
  6bc242:	74 40                	je     6bc284
  6bc244:	48 83 f8 03          	cmp    rax,0x3
  6bc248:	74 0b                	je     6bc255
  6bc24a:	48 83 f8 01          	cmp    rax,0x1
  6bc24e:	74 63                	je     6bc2b3
  6bc250:	e9 8d 00 00 00       	jmp    6bc2e2
  6bc255:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc259:	48 89 c7             	mov    rdi,rax
  6bc25c:	e8 d5 f5 e3 ff       	call   4fb836
  6bc261:	8b 10                	mov    edx,DWORD PTR [rax]
  6bc263:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6bc267:	8b 00                	mov    eax,DWORD PTR [rax]
  6bc269:	39 c2                	cmp    edx,eax
  6bc26b:	0f 94 c0             	sete   al
  6bc26e:	84 c0                	test   al,al
  6bc270:	74 06                	je     6bc278
  6bc272:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bc276:	eb 6e                	jmp    6bc2e6
  6bc278:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc27c:	48 89 c7             	mov    rdi,rax
  6bc27f:	e8 6c fd e3 ff       	call   4fbff0
  6bc284:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc288:	48 89 c7             	mov    rdi,rax
  6bc28b:	e8 a6 f5 e3 ff       	call   4fb836
  6bc290:	8b 10                	mov    edx,DWORD PTR [rax]
  6bc292:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6bc296:	8b 00                	mov    eax,DWORD PTR [rax]
  6bc298:	39 c2                	cmp    edx,eax
  6bc29a:	0f 94 c0             	sete   al
  6bc29d:	84 c0                	test   al,al
  6bc29f:	74 06                	je     6bc2a7
  6bc2a1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bc2a5:	eb 3f                	jmp    6bc2e6
  6bc2a7:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc2ab:	48 89 c7             	mov    rdi,rax
  6bc2ae:	e8 3d fd e3 ff       	call   4fbff0
  6bc2b3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc2b7:	48 89 c7             	mov    rdi,rax
  6bc2ba:	e8 77 f5 e3 ff       	call   4fb836
  6bc2bf:	8b 10                	mov    edx,DWORD PTR [rax]
  6bc2c1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6bc2c5:	8b 00                	mov    eax,DWORD PTR [rax]
  6bc2c7:	39 c2                	cmp    edx,eax
  6bc2c9:	0f 94 c0             	sete   al
  6bc2cc:	84 c0                	test   al,al
  6bc2ce:	74 06                	je     6bc2d6
  6bc2d0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bc2d4:	eb 10                	jmp    6bc2e6
  6bc2d6:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bc2da:	48 89 c7             	mov    rdi,rax
  6bc2dd:	e8 0e fd e3 ff       	call   4fbff0
  6bc2e2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6bc2e6:	c9                   	leave
  6bc2e7:	c3                   	ret
