
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006692ce:
  6692ce:	55                   	push   rbp
  6692cf:	48 89 e5             	mov    rbp,rsp
  6692d2:	53                   	push   rbx
  6692d3:	48 83 ec 48          	sub    rsp,0x48
  6692d7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6692db:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6692de:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  6692e2:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  6692e5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6692e9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6692ed:	48 8b 05 d4 51 82 01 	mov    rax,QWORD PTR [rip+0x18251d4]        # 1e8e4c8
  6692f4:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6692fb:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6692fe:	89 d6                	mov    esi,edx
  669300:	48 89 c7             	mov    rdi,rax
  669303:	e8 34 bc e6 ff       	call   4d4f3c
  669308:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66930c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669310:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  669314:	0f b6 c0             	movzx  eax,al
  669317:	89 c6                	mov    esi,eax
  669319:	48 8b 05 a8 51 82 01 	mov    rax,QWORD PTR [rip+0x18251a8]        # 1e8e4c8
  669320:	48 8d b8 98 ea 12 00 	lea    rdi,[rax+0x12ea98]
  669327:	e8 a0 34 57 00       	call   bdc7cc
  66932c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  669330:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  669335:	0f 84 84 01 00 00    	je     6694bf
  66933b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  669340:	0f 84 7c 01 00 00    	je     6694c2
  669346:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66934a:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66934e:	0f b6 c0             	movzx  eax,al
  669351:	83 f8 01             	cmp    eax,0x1
  669354:	0f 84 db 00 00 00    	je     669435
  66935a:	83 f8 01             	cmp    eax,0x1
  66935d:	7f 09                	jg     669368
  66935f:	85 c0                	test   eax,eax
  669361:	74 1c                	je     66937f
  669363:	e9 5b 01 00 00       	jmp    6694c3
  669368:	83 f8 02             	cmp    eax,0x2
  66936b:	0f 84 25 01 00 00    	je     669496
  669371:	83 f8 03             	cmp    eax,0x3
  669374:	0f 84 86 00 00 00    	je     669400
  66937a:	e9 44 01 00 00       	jmp    6694c3
  66937f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669383:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  669387:	3c 01                	cmp    al,0x1
  669389:	75 3d                	jne    6693c8
  66938b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66938f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  669392:	48 83 c0 18          	add    rax,0x18
  669396:	48 8b 00             	mov    rax,QWORD PTR [rax]
  669399:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  66939d:	48 8d 7a 08          	lea    rdi,[rdx+0x8]
  6693a1:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6693a5:	0f b6 52 07          	movzx  edx,BYTE PTR [rdx+0x7]
  6693a9:	0f b6 ca             	movzx  ecx,dl
  6693ac:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6693b0:	8b 52 03             	mov    edx,DWORD PTR [rdx+0x3]
  6693b3:	48 8b 75 e0          	mov    rsi,QWORD PTR [rbp-0x20]
  6693b7:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  6693bb:	49 89 f8             	mov    r8,rdi
  6693be:	48 89 df             	mov    rdi,rbx
  6693c1:	ff d0                	call   rax
  6693c3:	e9 fb 00 00 00       	jmp    6694c3
  6693c8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6693cc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6693cf:	48 83 c0 18          	add    rax,0x18
  6693d3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6693d6:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6693da:	0f b6 52 07          	movzx  edx,BYTE PTR [rdx+0x7]
  6693de:	0f b6 ca             	movzx  ecx,dl
  6693e1:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6693e5:	8b 52 03             	mov    edx,DWORD PTR [rdx+0x3]
  6693e8:	48 8b 75 e0          	mov    rsi,QWORD PTR [rbp-0x20]
  6693ec:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  6693f0:	41 b8 00 00 00 00    	mov    r8d,0x0
  6693f6:	48 89 df             	mov    rdi,rbx
  6693f9:	ff d0                	call   rax
  6693fb:	e9 c3 00 00 00       	jmp    6694c3
  669400:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669404:	48 8b 00             	mov    rax,QWORD PTR [rax]
  669407:	48 83 c0 30          	add    rax,0x30
  66940b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66940e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  669412:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  669416:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  66941a:	8b 52 03             	mov    edx,DWORD PTR [rdx+0x3]
  66941d:	48 8b 75 e0          	mov    rsi,QWORD PTR [rbp-0x20]
  669421:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  669425:	41 b8 00 00 00 00    	mov    r8d,0x0
  66942b:	48 89 df             	mov    rdi,rbx
  66942e:	ff d0                	call   rax
  669430:	e9 8e 00 00 00       	jmp    6694c3
  669435:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669439:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  66943d:	3c 01                	cmp    al,0x1
  66943f:	75 2c                	jne    66946d
  669441:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669445:	48 8b 00             	mov    rax,QWORD PTR [rax]
  669448:	48 83 c0 28          	add    rax,0x28
  66944c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66944f:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  669453:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  669457:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  66945b:	8b 52 03             	mov    edx,DWORD PTR [rdx+0x3]
  66945e:	48 8b 75 e0          	mov    rsi,QWORD PTR [rbp-0x20]
  669462:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  669466:	48 89 df             	mov    rdi,rbx
  669469:	ff d0                	call   rax
  66946b:	eb 56                	jmp    6694c3
  66946d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669471:	48 8b 00             	mov    rax,QWORD PTR [rax]
  669474:	48 83 c0 28          	add    rax,0x28
  669478:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66947b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  66947f:	8b 52 03             	mov    edx,DWORD PTR [rdx+0x3]
  669482:	48 8b 75 e0          	mov    rsi,QWORD PTR [rbp-0x20]
  669486:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  66948a:	b9 00 00 00 00       	mov    ecx,0x0
  66948f:	48 89 df             	mov    rdi,rbx
  669492:	ff d0                	call   rax
  669494:	eb 2d                	jmp    6694c3
  669496:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66949a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66949d:	48 83 c0 20          	add    rax,0x20
  6694a1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6694a4:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6694a8:	8b 52 03             	mov    edx,DWORD PTR [rdx+0x3]
  6694ab:	48 8b 75 e0          	mov    rsi,QWORD PTR [rbp-0x20]
  6694af:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  6694b3:	b9 00 00 00 00       	mov    ecx,0x0
  6694b8:	48 89 df             	mov    rdi,rbx
  6694bb:	ff d0                	call   rax
  6694bd:	eb 04                	jmp    6694c3
  6694bf:	90                   	nop
  6694c0:	eb 01                	jmp    6694c3
  6694c2:	90                   	nop
  6694c3:	48 83 c4 48          	add    rsp,0x48
  6694c7:	5b                   	pop    rbx
  6694c8:	c9                   	leave
  6694c9:	c3                   	ret
