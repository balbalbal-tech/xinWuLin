  77aa3e:	55                   	push   rbp
  77aa3f:	48 89 e5             	mov    rbp,rsp
  77aa42:	53                   	push   rbx
  77aa43:	48 81 ec 58 01 00 00 	sub    rsp,0x158
  77aa4a:	48 89 bd 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rdi
  77aa51:	89 b5 34 ff ff ff    	mov    DWORD PTR [rbp-0xcc],esi
  77aa57:	89 95 30 ff ff ff    	mov    DWORD PTR [rbp-0xd0],edx
  77aa5d:	89 8d 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],ecx
  77aa63:	44 89 85 28 ff ff ff 	mov    DWORD PTR [rbp-0xd8],r8d
  77aa6a:	44 89 8d 24 ff ff ff 	mov    DWORD PTR [rbp-0xdc],r9d
  77aa71:	83 bd 30 ff ff ff 00 	cmp    DWORD PTR [rbp-0xd0],0x0
  77aa78:	7f 0a                	jg     77aa84
  77aa7a:	b8 00 00 00 00       	mov    eax,0x0
  77aa7f:	e9 f8 01 00 00       	jmp    77ac7c
  77aa84:	8b 85 28 ff ff ff    	mov    eax,DWORD PTR [rbp-0xd8]
  77aa8a:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  77aa8d:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  77aa93:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  77aa96:	48 8b 05 cb 34 71 01 	mov    rax,QWORD PTR [rip+0x17134cb]        # 1e8df68
  77aa9d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  77aaa0:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  77aaa6:	48 98                	cdqe
  77aaa8:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  77aaaf:	48 01 c2             	add    rdx,rax
  77aab2:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  77aab6:	48 89 c6             	mov    rsi,rax
  77aab9:	48 89 d7             	mov    rdi,rdx
  77aabc:	e8 51 31 f6 ff       	call   6ddc12
  77aac1:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  77aac7:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  77aaca:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  77aacd:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  77aad0:	48 8b 0d 91 34 71 01 	mov    rcx,QWORD PTR [rip+0x1713491]        # 1e8df68
  77aad7:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  77aada:	8b 8d 2c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd4]
  77aae0:	48 63 c9             	movsxd rcx,ecx
  77aae3:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  77aaea:	48 01 cb             	add    rbx,rcx
  77aaed:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  77aaf1:	4c 8d 41 0c          	lea    r8,[rcx+0xc]
  77aaf5:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  77aaf9:	48 8d 79 08          	lea    rdi,[rcx+0x8]
  77aafd:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  77ab01:	48 83 c1 04          	add    rcx,0x4
  77ab05:	48 8d 75 b0          	lea    rsi,[rbp-0x50]
  77ab09:	48 83 c6 14          	add    rsi,0x14
  77ab0d:	48 89 74 24 08       	mov    QWORD PTR [rsp+0x8],rsi
  77ab12:	48 8d 75 b0          	lea    rsi,[rbp-0x50]
  77ab16:	48 83 c6 10          	add    rsi,0x10
  77ab1a:	48 89 34 24          	mov    QWORD PTR [rsp],rsi
  77ab1e:	4d 89 c1             	mov    r9,r8
  77ab21:	49 89 f8             	mov    r8,rdi
  77ab24:	89 c6                	mov    esi,eax
  77ab26:	48 89 df             	mov    rdi,rbx
  77ab29:	e8 b0 ef f5 ff       	call   6d9ade
  77ab2e:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
  77ab35:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  77ab3c:	8b 85 30 ff ff ff    	mov    eax,DWORD PTR [rbp-0xd0]
  77ab42:	48 89 d6             	mov    rsi,rdx
  77ab45:	89 c7                	mov    edi,eax
  77ab47:	e8 ae 8b 03 00       	call   7b36fa
  77ab4c:	48 8b 05 75 39 71 01 	mov    rax,QWORD PTR [rip+0x1713975]        # 1e8e4c8
  77ab53:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  77ab5a:	8b 95 30 ff ff ff    	mov    edx,DWORD PTR [rbp-0xd0]
  77ab60:	89 d6                	mov    esi,edx
  77ab62:	48 89 c7             	mov    rdi,rax
  77ab65:	e8 16 93 d7 ff       	call   4f3e80
  77ab6a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  77ab6e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  77ab73:	0f 84 c3 00 00 00    	je     77ac3c
  77ab79:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  77ab7d:	8b 80 60 05 00 00    	mov    eax,DWORD PTR [rax+0x560]
  77ab83:	48 8b 95 40 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc0]
  77ab8a:	48 89 54 24 18       	mov    QWORD PTR [rsp+0x18],rdx
  77ab8f:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  77ab96:	48 89 54 24 20       	mov    QWORD PTR [rsp+0x20],rdx
  77ab9b:	48 8b 95 50 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb0]
  77aba2:	48 89 54 24 28       	mov    QWORD PTR [rsp+0x28],rdx
  77aba7:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  77abae:	48 89 54 24 30       	mov    QWORD PTR [rsp+0x30],rdx
  77abb3:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  77abba:	48 89 54 24 38       	mov    QWORD PTR [rsp+0x38],rdx
  77abbf:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  77abc6:	48 89 54 24 40       	mov    QWORD PTR [rsp+0x40],rdx
  77abcb:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  77abd2:	48 89 54 24 48       	mov    QWORD PTR [rsp+0x48],rdx
  77abd7:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  77abde:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
  77abe3:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  77abe7:	48 89 54 24 58       	mov    QWORD PTR [rsp+0x58],rdx
  77abec:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  77abf0:	48 89 54 24 60       	mov    QWORD PTR [rsp+0x60],rdx
  77abf5:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  77abf9:	48 89 54 24 68       	mov    QWORD PTR [rsp+0x68],rdx
  77abfe:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  77ac02:	48 89 54 24 70       	mov    QWORD PTR [rsp+0x70],rdx
  77ac07:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  77ac0a:	89 54 24 78          	mov    DWORD PTR [rsp+0x78],edx
  77ac0e:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  77ac12:	48 89 14 24          	mov    QWORD PTR [rsp],rdx
  77ac16:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  77ac1a:	48 89 54 24 08       	mov    QWORD PTR [rsp+0x8],rdx
  77ac1f:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  77ac23:	48 89 54 24 10       	mov    QWORD PTR [rsp+0x10],rdx
  77ac28:	89 c6                	mov    esi,eax
  77ac2a:	48 8b 05 ef 16 71 01 	mov    rax,QWORD PTR [rip+0x17116ef]        # 1e8c320
  77ac31:	48 89 c7             	mov    rdi,rax
  77ac34:	e8 bd 72 03 00       	call   7b1ef6
  77ac39:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77ac3c:	83 7d e4 ff          	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  77ac40:	75 07                	jne    77ac49
  77ac42:	b8 00 00 00 00       	mov    eax,0x0
  77ac47:	eb 33                	jmp    77ac7c
  77ac49:	48 8b 05 d0 16 71 01 	mov    rax,QWORD PTR [rip+0x17116d0]        # 1e8c320
  77ac50:	48 89 c7             	mov    rdi,rax
  77ac53:	e8 ba 77 d7 ff       	call   4f2412
  77ac58:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77ac5b:	48 63 d2             	movsxd rdx,edx
  77ac5e:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  77ac65:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  77ac69:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  77ac6f:	89 c6                	mov    esi,eax
  77ac71:	48 89 d7             	mov    rdi,rdx
  77ac74:	e8 07 0d 03 00       	call   7ab980
  77ac79:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ac7c:	48 81 c4 58 01 00 00 	add    rsp,0x158
  77ac83:	5b                   	pop    rbx
  77ac84:	c9                   	leave
  77ac85:	c3                   	ret
