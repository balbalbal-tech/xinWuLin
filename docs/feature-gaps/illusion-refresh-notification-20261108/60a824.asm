  60a824:	55                   	push   rbp
  60a825:	48 89 e5             	mov    rbp,rsp
  60a828:	41 54                	push   r12
  60a82a:	53                   	push   rbx
  60a82b:	48 83 ec 40          	sub    rsp,0x40
  60a82f:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  60a833:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a837:	be 84 00 00 00       	mov    esi,0x84
  60a83c:	48 89 c7             	mov    rdi,rax
  60a83f:	e8 f6 9f ec ff       	call   4d483a
  60a844:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  60a847:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a84b:	be c1 00 00 00       	mov    esi,0xc1
  60a850:	48 89 c7             	mov    rdi,rax
  60a853:	e8 e2 9f ec ff       	call   4d483a
  60a858:	83 e0 02             	and    eax,0x2
  60a85b:	85 c0                	test   eax,eax
  60a85d:	0f 95 c0             	setne  al
  60a860:	84 c0                	test   al,al
  60a862:	74 14                	je     60a878
  60a864:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a868:	be 6b 01 00 00       	mov    esi,0x16b
  60a86d:	48 89 c7             	mov    rdi,rax
  60a870:	e8 c5 9f ec ff       	call   4d483a
  60a875:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  60a878:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a87c:	be 7a 01 00 00       	mov    esi,0x17a
  60a881:	48 89 c7             	mov    rdi,rax
  60a884:	e8 b1 9f ec ff       	call   4d483a
  60a889:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  60a88c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a890:	be 78 01 00 00       	mov    esi,0x178
  60a895:	48 89 c7             	mov    rdi,rax
  60a898:	e8 9d 9f ec ff       	call   4d483a
  60a89d:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  60a8a0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a8a4:	be 85 00 00 00       	mov    esi,0x85
  60a8a9:	48 89 c7             	mov    rdi,rax
  60a8ac:	e8 89 9f ec ff       	call   4d483a
  60a8b1:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  60a8b4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a8b8:	be a8 00 00 00       	mov    esi,0xa8
  60a8bd:	48 89 c7             	mov    rdi,rax
  60a8c0:	e8 75 9f ec ff       	call   4d483a
  60a8c5:	83 e0 01             	and    eax,0x1
  60a8c8:	84 c0                	test   al,al
  60a8ca:	74 14                	je     60a8e0
  60a8cc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a8d0:	be 87 00 00 00       	mov    esi,0x87
  60a8d5:	48 89 c7             	mov    rdi,rax
  60a8d8:	e8 5d 9f ec ff       	call   4d483a
  60a8dd:	01 45 cc             	add    DWORD PTR [rbp-0x34],eax
  60a8e0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a8e4:	be 86 00 00 00       	mov    esi,0x86
  60a8e9:	48 89 c7             	mov    rdi,rax
  60a8ec:	e8 49 9f ec ff       	call   4d483a
  60a8f1:	29 45 cc             	sub    DWORD PTR [rbp-0x34],eax
  60a8f4:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  60a8f8:	79 07                	jns    60a901
  60a8fa:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  60a901:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a905:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a90c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60a912:	83 f8 05             	cmp    eax,0x5
  60a915:	0f 85 a4 00 00 00    	jne    60a9bf
  60a91b:	48 8b 05 a6 3b 88 01 	mov    rax,QWORD PTR [rip+0x1883ba6]        # 1e8e4c8
  60a922:	8b 90 f4 39 06 00    	mov    edx,DWORD PTR [rax+0x639f4]
  60a928:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  60a92b:	83 c0 64             	add    eax,0x64
  60a92e:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  60a931:	2b 45 cc             	sub    eax,DWORD PTR [rbp-0x34]
  60a934:	89 d1                	mov    ecx,edx
  60a936:	0f af c8             	imul   ecx,eax
  60a939:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a93e:	89 c8                	mov    eax,ecx
  60a940:	f7 ea                	imul   edx
  60a942:	c1 fa 05             	sar    edx,0x5
  60a945:	89 c8                	mov    eax,ecx
  60a947:	c1 f8 1f             	sar    eax,0x1f
  60a94a:	89 d1                	mov    ecx,edx
  60a94c:	29 c1                	sub    ecx,eax
  60a94e:	89 c8                	mov    eax,ecx
  60a950:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  60a953:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  60a957:	7e 0e                	jle    60a967
  60a959:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60a95c:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  60a95f:	7e 06                	jle    60a967
  60a961:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  60a964:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  60a967:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  60a96b:	7f 07                	jg     60a974
  60a96d:	c7 45 d8 01 00 00 00 	mov    DWORD PTR [rbp-0x28],0x1
  60a974:	48 8b 05 4d 3b 88 01 	mov    rax,QWORD PTR [rip+0x1883b4d]        # 1e8e4c8
  60a97b:	8b 90 f0 39 06 00    	mov    edx,DWORD PTR [rax+0x639f0]
  60a981:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  60a984:	83 c0 64             	add    eax,0x64
  60a987:	2b 45 cc             	sub    eax,DWORD PTR [rbp-0x34]
  60a98a:	89 d1                	mov    ecx,edx
  60a98c:	0f af c8             	imul   ecx,eax
  60a98f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a994:	89 c8                	mov    eax,ecx
  60a996:	f7 ea                	imul   edx
  60a998:	c1 fa 05             	sar    edx,0x5
  60a99b:	89 c8                	mov    eax,ecx
  60a99d:	c1 f8 1f             	sar    eax,0x1f
  60a9a0:	89 d1                	mov    ecx,edx
  60a9a2:	29 c1                	sub    ecx,eax
  60a9a4:	89 c8                	mov    eax,ecx
  60a9a6:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  60a9a9:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  60a9ad:	0f 8f ad 01 00 00    	jg     60ab60
  60a9b3:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  60a9ba:	e9 a1 01 00 00       	jmp    60ab60
  60a9bf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a9c3:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a9ca:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60a9d0:	83 f8 07             	cmp    eax,0x7
  60a9d3:	0f 85 19 01 00 00    	jne    60aaf2
  60a9d9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a9dd:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a9e4:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  60a9ea:	85 c0                	test   eax,eax
  60a9ec:	0f 8e 00 01 00 00    	jle    60aaf2
  60a9f2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a9f6:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a9fd:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  60aa03:	85 c0                	test   eax,eax
  60aa05:	0f 8e e7 00 00 00    	jle    60aaf2
  60aa0b:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  60aa12:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  60aa19:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60aa1d:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60aa24:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  60aa2a:	48 8b 05 97 3a 88 01 	mov    rax,QWORD PTR [rip+0x1883a97]        # 1e8e4c8
  60aa31:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60aa38:	89 d6                	mov    esi,edx
  60aa3a:	48 89 c7             	mov    rdi,rax
  60aa3d:	e8 ec 09 eb ff       	call   4bb42e
  60aa42:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60aa46:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60aa4b:	74 28                	je     60aa75
  60aa4d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60aa51:	48 89 c7             	mov    rdi,rax
  60aa54:	e8 71 f4 ea ff       	call   4b9eca
  60aa59:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  60aa5d:	48 8b 92 90 0a 00 00 	mov    rdx,QWORD PTR [rdx+0xa90]
  60aa64:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  60aa6a:	39 d0                	cmp    eax,edx
  60aa6c:	75 07                	jne    60aa75
  60aa6e:	b8 01 00 00 00       	mov    eax,0x1
  60aa73:	eb 05                	jmp    60aa7a
  60aa75:	b8 00 00 00 00       	mov    eax,0x0
  60aa7a:	84 c0                	test   al,al
  60aa7c:	0f 84 da 00 00 00    	je     60ab5c
  60aa82:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60aa86:	48 05 c0 01 00 00    	add    rax,0x1c0
  60aa8c:	be 9a 00 00 00       	mov    esi,0x9a
  60aa91:	48 89 c7             	mov    rdi,rax
  60aa94:	e8 a1 9d ec ff       	call   4d483a
  60aa99:	89 c3                	mov    ebx,eax
  60aa9b:	48 8b 05 26 3a 88 01 	mov    rax,QWORD PTR [rip+0x1883a26]        # 1e8e4c8
  60aaa2:	44 8b a0 f4 39 06 00 	mov    r12d,DWORD PTR [rax+0x639f4]
  60aaa9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60aaad:	48 05 c0 01 00 00    	add    rax,0x1c0
  60aab3:	be 8e 01 00 00       	mov    esi,0x18e
  60aab8:	48 89 c7             	mov    rdi,rax
  60aabb:	e8 7a 9d ec ff       	call   4d483a
  60aac0:	44 89 e1             	mov    ecx,r12d
  60aac3:	0f af c8             	imul   ecx,eax
  60aac6:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60aacb:	89 c8                	mov    eax,ecx
  60aacd:	f7 ea                	imul   edx
  60aacf:	c1 fa 05             	sar    edx,0x5
  60aad2:	89 c8                	mov    eax,ecx
  60aad4:	c1 f8 1f             	sar    eax,0x1f
  60aad7:	89 d1                	mov    ecx,edx
  60aad9:	29 c1                	sub    ecx,eax
  60aadb:	89 c8                	mov    eax,ecx
  60aadd:	8d 04 03             	lea    eax,[rbx+rax*1]
  60aae0:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  60aae3:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  60aae7:	7f 76                	jg     60ab5f
  60aae9:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  60aaf0:	eb 6e                	jmp    60ab60
  60aaf2:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  60aaf9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60aafd:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ab04:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  60ab0b:	0f be d0             	movsx  edx,al
  60ab0e:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  60ab11:	83 c0 64             	add    eax,0x64
  60ab14:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  60ab17:	2b 45 cc             	sub    eax,DWORD PTR [rbp-0x34]
  60ab1a:	89 d1                	mov    ecx,edx
  60ab1c:	0f af c8             	imul   ecx,eax
  60ab1f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60ab24:	89 c8                	mov    eax,ecx
  60ab26:	f7 ea                	imul   edx
  60ab28:	c1 fa 05             	sar    edx,0x5
  60ab2b:	89 c8                	mov    eax,ecx
  60ab2d:	c1 f8 1f             	sar    eax,0x1f
  60ab30:	89 d1                	mov    ecx,edx
  60ab32:	29 c1                	sub    ecx,eax
  60ab34:	89 c8                	mov    eax,ecx
  60ab36:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  60ab39:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  60ab3d:	7e 0e                	jle    60ab4d
  60ab3f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  60ab42:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  60ab45:	7e 06                	jle    60ab4d
  60ab47:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  60ab4a:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  60ab4d:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  60ab51:	7f 0d                	jg     60ab60
  60ab53:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  60ab5a:	eb 04                	jmp    60ab60
  60ab5c:	90                   	nop
  60ab5d:	eb 01                	jmp    60ab60
  60ab5f:	90                   	nop
  60ab60:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  60ab63:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60ab67:	b9 00 00 00 00       	mov    ecx,0x0
  60ab6c:	be 9a 00 00 00       	mov    esi,0x9a
  60ab71:	48 89 c7             	mov    rdi,rax
  60ab74:	e8 67 00 00 00       	call   60abe0
  60ab79:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  60ab7c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60ab80:	b9 00 00 00 00       	mov    ecx,0x0
  60ab85:	be 99 00 00 00       	mov    esi,0x99
  60ab8a:	48 89 c7             	mov    rdi,rax
  60ab8d:	e8 4e 00 00 00       	call   60abe0
  60ab92:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60ab96:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ab9d:	48 89 c7             	mov    rdi,rax
  60aba0:	e8 ef 4f ff ff       	call   5ffb94
  60aba5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60aba9:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  60abae:	74 27                	je     60abd7
  60abb0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60abb4:	48 89 c7             	mov    rdi,rax
  60abb7:	e8 20 f3 ea ff       	call   4b9edc
  60abbc:	b9 00 00 00 00       	mov    ecx,0x0
  60abc1:	89 c2                	mov    edx,eax
  60abc3:	be 01 00 00 00       	mov    esi,0x1
  60abc8:	48 8b 05 79 06 88 01 	mov    rax,QWORD PTR [rip+0x1880679]        # 1e8b248
  60abcf:	48 89 c7             	mov    rdi,rax
  60abd2:	e8 03 56 50 00       	call   b101da
  60abd7:	48 83 c4 40          	add    rsp,0x40
  60abdb:	5b                   	pop    rbx
  60abdc:	41 5c                	pop    r12
  60abde:	c9                   	leave
  60abdf:	c3                   	ret
