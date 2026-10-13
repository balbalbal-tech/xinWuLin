Disassembly of section .text:

00000000004ad3a6:
  4ad3a6:	55                   	push   rbp
  4ad3a7:	48 89 e5             	mov    rbp,rsp
  4ad3aa:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ad3ae:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ad3b2:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
  4ad3b9:	c6 45 fb 00          	mov    BYTE PTR [rbp-0x5],0x0
  4ad3bd:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4ad3c4:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4ad3c9:	74 07                	je     4ad3d2
  4ad3cb:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4ad3d0:	75 09                	jne    4ad3db
  4ad3d2:	c7 45 f4 01 00 00 00 	mov    DWORD PTR [rbp-0xc],0x1
  4ad3d9:	eb 6b                	jmp    4ad446
  4ad3db:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad3df:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad3e1:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ad3e4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad3e8:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad3ea:	ba 35 00 00 00       	mov    edx,0x35
  4ad3ef:	0f af c2             	imul   eax,edx
  4ad3f2:	83 c0 05             	add    eax,0x5
  4ad3f5:	88 45 fb             	mov    BYTE PTR [rbp-0x5],al
  4ad3f8:	0f b6 55 fb          	movzx  edx,BYTE PTR [rbp-0x5]
  4ad3fc:	89 d0                	mov    eax,edx
  4ad3fe:	01 c0                	add    eax,eax
  4ad400:	01 d0                	add    eax,edx
  4ad402:	f7 d8                	neg    eax
  4ad404:	83 e8 63             	sub    eax,0x63
  4ad407:	89 c2                	mov    edx,eax
  4ad409:	0f b6 45 fb          	movzx  eax,BYTE PTR [rbp-0x5]
  4ad40d:	31 d0                	xor    eax,edx
  4ad40f:	88 45 fb             	mov    BYTE PTR [rbp-0x5],al
  4ad412:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ad416:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4ad419:	3a 45 fb             	cmp    al,BYTE PTR [rbp-0x5]
  4ad41c:	74 09                	je     4ad427
  4ad41e:	c7 45 f4 02 00 00 00 	mov    DWORD PTR [rbp-0xc],0x2
  4ad425:	eb 1f                	jmp    4ad446
  4ad427:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad42b:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad42d:	69 c0 0d 92 98 00    	imul   eax,eax,0x98920d
  4ad433:	8d 90 05 84 08 08    	lea    edx,[rax+0x8088405]
  4ad439:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad43d:	89 10                	mov    DWORD PTR [rax],edx
  4ad43f:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  4ad446:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ad449:	c9                   	leave
  4ad44a:	c3                   	ret
