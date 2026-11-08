  b3cfd8:	55                   	push   rbp
  b3cfd9:	48 89 e5             	mov    rbp,rsp
  b3cfdc:	53                   	push   rbx
  b3cfdd:	48 83 ec 58          	sub    rsp,0x58
  b3cfe1:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  b3cfe5:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  b3cfe9:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  b3cfed:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  b3cff1:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  b3cff6:	75 4d                	jne    b3d045
  b3cff8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b3cffc:	48 89 c7             	mov    rdi,rax
  b3cfff:	e8 b6 8e ff ff       	call   b35eba
  b3d004:	48 3b 45 a8          	cmp    rax,QWORD PTR [rbp-0x58]
  b3d008:	74 3b                	je     b3d045
  b3d00a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  b3d00e:	48 89 c7             	mov    rdi,rax
  b3d011:	e8 3a ff ff ff       	call   b3cf50
  b3d016:	48 89 c3             	mov    rbx,rax
  b3d019:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  b3d01d:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  b3d021:	48 89 d6             	mov    rsi,rdx
  b3d024:	48 89 c7             	mov    rdi,rax
  b3d027:	e8 22 92 ff ff       	call   b3624e
  b3d02c:	48 89 c1             	mov    rcx,rax
  b3d02f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b3d033:	48 89 da             	mov    rdx,rbx
  b3d036:	48 89 ce             	mov    rsi,rcx
  b3d039:	48 89 c7             	mov    rdi,rax
  b3d03c:	e8 67 03 92 ff       	call   45d3a8
  b3d041:	84 c0                	test   al,al
  b3d043:	74 07                	je     b3d04c
  b3d045:	b8 01 00 00 00       	mov    eax,0x1
  b3d04a:	eb 05                	jmp    b3d051
  b3d04c:	b8 00 00 00 00       	mov    eax,0x0
  b3d051:	88 45 e7             	mov    BYTE PTR [rbp-0x19],al
  b3d054:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  b3d058:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b3d05c:	48 89 d6             	mov    rsi,rdx
  b3d05f:	48 89 c7             	mov    rdi,rax
  b3d062:	e8 45 03 00 00       	call   b3d3ac
  b3d067:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  b3d06b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b3d06f:	48 8d 48 08          	lea    rcx,[rax+0x8]
  b3d073:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  b3d077:	0f b6 45 e7          	movzx  eax,BYTE PTR [rbp-0x19]
  b3d07b:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  b3d07f:	48 89 de             	mov    rsi,rbx
  b3d082:	89 c7                	mov    edi,eax
  b3d084:	e8 cf ef 90 ff       	call   44c058
  b3d089:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b3d08d:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  b3d091:	48 8d 50 01          	lea    rdx,[rax+0x1]
  b3d095:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b3d099:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  b3d09d:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  b3d0a1:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b3d0a5:	48 89 d6             	mov    rsi,rdx
  b3d0a8:	48 89 c7             	mov    rdi,rax
  b3d0ab:	e8 be 8f ff ff       	call   b3606e
  b3d0b0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  b3d0b4:	48 83 c4 58          	add    rsp,0x58
  b3d0b8:	5b                   	pop    rbx
  b3d0b9:	c9                   	leave
  b3d0ba:	c3                   	ret
