  720150:	55                   	push   rbp
  720151:	48 89 e5             	mov    rbp,rsp
  720154:	53                   	push   rbx
  720155:	48 83 ec 28          	sub    rsp,0x28
  720159:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72015d:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  720160:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  720164:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  720167:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  72016b:	74 25                	je     720192
  72016d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  720170:	89 c2                	mov    edx,eax
  720172:	f7 da                	neg    edx
  720174:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  720178:	48 05 c0 01 00 00    	add    rax,0x1c0
  72017e:	b9 01 00 00 00       	mov    ecx,0x1
  720183:	be 90 00 00 00       	mov    esi,0x90
  720188:	48 89 c7             	mov    rdi,rax
  72018b:	e8 50 aa ee ff       	call   60abe0
  720190:	eb 22                	jmp    7201b4
  720192:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  720196:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  72019d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7201a0:	b9 01 00 00 00       	mov    ecx,0x1
  7201a5:	89 c2                	mov    edx,eax
  7201a7:	be 90 00 00 00       	mov    esi,0x90
  7201ac:	48 89 df             	mov    rdi,rbx
  7201af:	e8 2c aa ee ff       	call   60abe0
  7201b4:	48 83 c4 28          	add    rsp,0x28
  7201b8:	5b                   	pop    rbx
  7201b9:	c9                   	leave
  7201ba:	c3                   	ret
