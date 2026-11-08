  9060e8:	55                   	push   rbp
  9060e9:	48 89 e5             	mov    rbp,rsp
  9060ec:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  9060f0:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  9060f3:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  9060f7:	7f 0a                	jg     906103
  9060f9:	b8 ff ff ff ff       	mov    eax,0xffffffff
  9060fe:	e9 b0 00 00 00       	jmp    9061b3
  906103:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
  90610a:	c7 45 f8 f4 01 00 00 	mov    DWORD PTR [rbp-0x8],0x1f4
  906111:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  906118:	eb 7c                	jmp    906196
  90611a:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  90611d:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  906121:	48 63 d0             	movsxd rdx,eax
  906124:	48 89 d0             	mov    rax,rdx
  906127:	48 01 c0             	add    rax,rax
  90612a:	48 01 d0             	add    rax,rdx
  90612d:	48 c1 e0 04          	shl    rax,0x4
  906131:	0f b7 44 08 08       	movzx  eax,WORD PTR [rax+rcx*1+0x8]
  906136:	0f b7 c0             	movzx  eax,ax
  906139:	2b 45 e4             	sub    eax,DWORD PTR [rbp-0x1c]
  90613c:	85 c0                	test   eax,eax
  90613e:	78 52                	js     906192
  906140:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  906143:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  906147:	48 63 d0             	movsxd rdx,eax
  90614a:	48 89 d0             	mov    rax,rdx
  90614d:	48 01 c0             	add    rax,rax
  906150:	48 01 d0             	add    rax,rdx
  906153:	48 c1 e0 04          	shl    rax,0x4
  906157:	0f b7 44 08 08       	movzx  eax,WORD PTR [rax+rcx*1+0x8]
  90615c:	0f b7 c0             	movzx  eax,ax
  90615f:	2b 45 e4             	sub    eax,DWORD PTR [rbp-0x1c]
  906162:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  906165:	7d 2b                	jge    906192
  906167:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  90616a:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  90616e:	48 63 d0             	movsxd rdx,eax
  906171:	48 89 d0             	mov    rax,rdx
  906174:	48 01 c0             	add    rax,rax
  906177:	48 01 d0             	add    rax,rdx
  90617a:	48 c1 e0 04          	shl    rax,0x4
  90617e:	0f b7 44 08 08       	movzx  eax,WORD PTR [rax+rcx*1+0x8]
  906183:	0f b7 c0             	movzx  eax,ax
  906186:	2b 45 e4             	sub    eax,DWORD PTR [rbp-0x1c]
  906189:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  90618c:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  90618f:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  906192:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  906196:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  90619a:	0f b7 80 08 18 00 00 	movzx  eax,WORD PTR [rax+0x1808]
  9061a1:	98                   	cwde
  9061a2:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  9061a5:	0f 9f c0             	setg   al
  9061a8:	84 c0                	test   al,al
  9061aa:	0f 85 6a ff ff ff    	jne    90611a
  9061b0:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  9061b3:	c9                   	leave
  9061b4:	c3                   	ret
