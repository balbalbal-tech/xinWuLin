# Bounded decoded slice; enclosing FDE 4ca9f6..4cb242; not a full function
  4caa9e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4caaa1:	89 d6                	mov    esi,edx
  4caaa3:	48 89 c7             	mov    rdi,rax
  4caaa6:	e8 43 39 0e 00       	call   5ae3ee
  4caaab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4caaaf:	48 89 c7             	mov    rdi,rax
  4caab2:	e8 7b 10 00 00       	call   4cbb32
  4caab7:	89 c2                	mov    edx,eax
  4caab9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caabd:	89 d6                	mov    esi,edx
  4caabf:	48 89 c7             	mov    rdi,rax
  4caac2:	e8 b1 9d 00 00       	call   4d4878
  4caac7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caacb:	48 89 c7             	mov    rdi,rax
  4caace:	e8 f7 f3 fe ff       	call   4b9eca
  4caad3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4caad6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4caada:	48 8d 90 80 a8 12 00 	lea    rdx,[rax+0x12a880]
  4caae1:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4caae5:	48 89 c6             	mov    rsi,rax
  4caae8:	48 89 d7             	mov    rdi,rdx
  4caaeb:	e8 68 a1 00 00       	call   4d4c58
  4caaf0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4caaf3:	89 10                	mov    DWORD PTR [rax],edx
  4caaf5:	83 7d c4 ff          	cmp    DWORD PTR [rbp-0x3c],0xffffffff
  4caaf9:	75 07                	jne    4cab02
  4caafb:	b8 01 00 00 00       	mov    eax,0x1
  4cab00:	eb 05                	jmp    4cab07
  4cab02:	b8 00 00 00 00       	mov    eax,0x0
  4cab07:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  4cab0b:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  4cab0e:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cab11:	8b 75 c4             	mov    esi,DWORD PTR [rbp-0x3c]
  4cab14:	41 89 c0             	mov    r8d,eax
  4cab17:	48 89 df             	mov    rdi,rbx
  4cab1a:	e8 d7 28 0e 00       	call   5ad3f6
  4cab1f:	85 c0                	test   eax,eax
  4cab21:	0f 94 c0             	sete   al
  4cab24:	84 c0                	test   al,al
  4cab26:	74 64                	je     4cab8c
  4cab28:	48 8b 05 99 39 9c 01 	mov    rax,QWORD PTR [rip+0x19c3999]        # 1e8e4c8
  4cab2f:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  4cab32:	8b 75 b4             	mov    esi,DWORD PTR [rbp-0x4c]
  4cab35:	8b 5d b8             	mov    ebx,DWORD PTR [rbp-0x48]
  4cab38:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cab3b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4cab3e:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  4cab41:	41 89 f1             	mov    r9d,esi
  4cab44:	41 89 d8             	mov    r8d,ebx
  4cab47:	89 d1                	mov    ecx,edx
  4cab49:	89 c2                	mov    edx,eax
