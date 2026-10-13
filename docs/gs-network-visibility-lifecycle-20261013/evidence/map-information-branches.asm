
# 0x6409b7..0x640a63 exclusive

  6409b7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6409bb:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  6409be:	3b 45 8c             	cmp    eax,DWORD PTR [rbp-0x74]
  6409c1:	0f 85 85 00 00 00    	jne    640a4c
  6409c7:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  6409cb:	8b 4d 84             	mov    ecx,DWORD PTR [rbp-0x7c]
  6409ce:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  6409d1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6409d5:	41 b9 01 00 00 00    	mov    r9d,0x1
  6409db:	41 b8 01 00 00 00    	mov    r8d,0x1
  6409e1:	48 89 de             	mov    rsi,rbx
  6409e4:	48 89 c7             	mov    rdi,rax
  6409e7:	e8 04 f8 ff ff       	call   6401f0
  6409ec:	85 c0                	test   eax,eax
  6409ee:	0f 95 c0             	setne  al
  6409f1:	84 c0                	test   al,al
  6409f3:	74 4d                	je     640a42
  6409f5:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6409fa:	74 3c                	je     640a38
  6409fc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  640a00:	8b 98 fc 02 00 00    	mov    ebx,DWORD PTR [rax+0x2fc]
  640a06:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  640a0a:	48 89 c7             	mov    rdi,rax
  640a0d:	e8 aa 3e e9 ff       	call   4d48bc
  640a12:	48 8b 15 4f d5 84 01 	mov    rdx,QWORD PTR [rip+0x184d54f]        # 1e8df68
  640a19:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  640a1c:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  640a1f:	48 63 d2             	movsxd rdx,edx
  640a22:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  640a29:	48 01 d1             	add    rcx,rdx
  640a2c:	89 da                	mov    edx,ebx
  640a2e:	89 c6                	mov    esi,eax
  640a30:	48 89 cf             	mov    rdi,rcx
  640a33:	e8 0e cc 09 00       	call   6dd646
  640a38:	b8 01 00 00 00       	mov    eax,0x1
  640a3d:	e9 bb 05 00 00       	jmp    640ffd
  640a42:	b8 00 00 00 00       	mov    eax,0x0
  640a47:	e9 b1 05 00 00       	jmp    640ffd
  640a4c:	48 8b 05 15 d5 84 01 	mov    rax,QWORD PTR [rip+0x184d515]        # 1e8df68
  640a53:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  640a56:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  640a59:	48 98                	cdqe
  640a5b:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  640a62:	48 8d 3c 02          	lea    rdi,[rdx+rax*1]

# 0x640e83..0x640ebf exclusive

  640e83:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  640e87:	8b 98 fc 02 00 00    	mov    ebx,DWORD PTR [rax+0x2fc]
  640e8d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  640e91:	48 89 c7             	mov    rdi,rax
  640e94:	e8 23 3a e9 ff       	call   4d48bc
  640e99:	48 8b 15 c8 d0 84 01 	mov    rdx,QWORD PTR [rip+0x184d0c8]        # 1e8df68
  640ea0:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  640ea3:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  640ea6:	48 63 d2             	movsxd rdx,edx
  640ea9:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  640eb0:	48 01 d1             	add    rcx,rdx
  640eb3:	89 da                	mov    edx,ebx
  640eb5:	89 c6                	mov    esi,eax
  640eb7:	48 89 cf             	mov    rdi,rcx
  640eba:	e8 87 c7 09 00       	call   6dd646
