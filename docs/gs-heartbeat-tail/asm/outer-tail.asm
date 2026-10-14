
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005aaada:
  5aaada:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaade:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aaae4:	25 80 00 00 00       	and    eax,0x80
  5aaae9:	85 c0                	test   eax,eax
  5aaaeb:	75 0c                	jne    5aaaf9
  5aaaed:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaaf1:	48 89 c7             	mov    rdi,rax
  5aaaf4:	e8 21 50 00 00       	call   5afb1a
  5aaaf9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaafd:	48 89 c7             	mov    rdi,rax
  5aab00:	e8 e9 f3 f0 ff       	call   4b9eee
  5aab05:	85 c0                	test   eax,eax
  5aab07:	0f 95 c0             	setne  al
  5aab0a:	84 c0                	test   al,al
  5aab0c:	74 6c                	je     5aab7a
  5aab0e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab12:	48 89 c7             	mov    rdi,rax
  5aab15:	e8 ee f3 f0 ff       	call   4b9f08
  5aab1a:	89 c2                	mov    edx,eax
  5aab1c:	48 8b 05 a5 39 8e 01 	mov    rax,QWORD PTR [rip+0x18e39a5]        # 1e8e4c8
  5aab23:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5aab2a:	89 d6                	mov    esi,edx
  5aab2c:	48 89 c7             	mov    rdi,rax
  5aab2f:	e8 08 a4 f2 ff       	call   4d4f3c
  5aab34:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5aab38:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5aab3d:	74 1c                	je     5aab5b
  5aab3f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5aab43:	be 00 00 04 00       	mov    esi,0x40000
  5aab48:	48 89 c7             	mov    rdi,rax
  5aab4b:	e8 68 9e f2 ff       	call   4d49b8
  5aab50:	85 c0                	test   eax,eax
  5aab52:	74 07                	je     5aab5b
  5aab54:	b8 01 00 00 00       	mov    eax,0x1
  5aab59:	eb 05                	jmp    5aab60
  5aab5b:	b8 00 00 00 00       	mov    eax,0x0
  5aab60:	84 c0                	test   al,al
  5aab62:	0f 85 52 03 00 00    	jne    5aaeba
  5aab68:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab6c:	48 05 d8 14 00 00    	add    rax,0x14d8
  5aab72:	48 89 c7             	mov    rdi,rax
  5aab75:	e8 84 9f 10 00       	call   6b4afe
  5aab7a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab7e:	be 00 10 00 00       	mov    esi,0x1000
  5aab83:	48 89 c7             	mov    rdi,rax
  5aab86:	e8 57 9d f2 ff       	call   4d48e2
  5aab8b:	85 c0                	test   eax,eax
  5aab8d:	0f 95 c0             	setne  al
  5aab90:	84 c0                	test   al,al
  5aab92:	74 45                	je     5aabd9
  5aab94:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab98:	48 89 c7             	mov    rdi,rax
  5aab9b:	e8 f6 8a 01 00       	call   5c3696
  5aaba0:	85 c0                	test   eax,eax
  5aaba2:	0f 94 c0             	sete   al
  5aaba5:	84 c0                	test   al,al
  5aaba7:	74 30                	je     5aabd9
  5aaba9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabad:	66 c7 80 b8 18 00 00 	mov    WORD PTR [rax+0x18b8],0x0
  5aabb4:	00 00 
  5aabb6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabba:	66 c7 80 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],0x0
  5aabc1:	00 00 
  5aabc3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabc7:	ba 00 00 00 00       	mov    edx,0x0
  5aabcc:	be 00 10 00 00       	mov    esi,0x1000
  5aabd1:	48 89 c7             	mov    rdi,rax
  5aabd4:	e8 bf e7 ff ff       	call   5a9398
  5aabd9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabdd:	be 00 00 40 00       	mov    esi,0x400000
  5aabe2:	48 89 c7             	mov    rdi,rax
  5aabe5:	e8 f8 9c f2 ff       	call   4d48e2
  5aabea:	85 c0                	test   eax,eax
  5aabec:	0f 95 c0             	setne  al
  5aabef:	84 c0                	test   al,al
  5aabf1:	0f 84 fc 00 00 00    	je     5aacf3
  5aabf7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabfb:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  5aabfe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac02:	8b 80 a8 13 00 00    	mov    eax,DWORD PTR [rax+0x13a8]
  5aac08:	39 c2                	cmp    edx,eax
  5aac0a:	74 1b                	je     5aac27
  5aac0c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac10:	ba 00 00 00 00       	mov    edx,0x0
  5aac15:	be 00 00 40 00       	mov    esi,0x400000
  5aac1a:	48 89 c7             	mov    rdi,rax
  5aac1d:	e8 76 e7 ff ff       	call   5a9398
  5aac22:	e9 cc 00 00 00       	jmp    5aacf3
  5aac27:	48 8b 05 9a 38 8e 01 	mov    rax,QWORD PTR [rip+0x18e389a]        # 1e8e4c8
  5aac2e:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aac31:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac35:	8b 80 bc 13 00 00    	mov    eax,DWORD PTR [rax+0x13bc]
  5aac3b:	39 c2                	cmp    edx,eax
  5aac3d:	0f 85 82 00 00 00    	jne    5aacc5
  5aac43:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac47:	8b 88 b0 13 00 00    	mov    ecx,DWORD PTR [rax+0x13b0]
  5aac4d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac51:	8b 90 ac 13 00 00    	mov    edx,DWORD PTR [rax+0x13ac]
  5aac57:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac5b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aac61:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aac67:	48 89 c6             	mov    rsi,rax
  5aac6a:	48 8b 05 77 1d 8e 01 	mov    rax,QWORD PTR [rip+0x18e1d77]        # 1e8c9e8
  5aac71:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5aac78:	e8 73 55 09 00       	call   6401f0
  5aac7d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac81:	be 04 00 00 00       	mov    esi,0x4
  5aac86:	48 89 c7             	mov    rdi,rax
  5aac89:	e8 54 9c f2 ff       	call   4d48e2
  5aac8e:	85 c0                	test   eax,eax
  5aac90:	0f 94 c0             	sete   al
  5aac93:	84 c0                	test   al,al
  5aac95:	74 5c                	je     5aacf3
  5aac97:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac9b:	ba 01 00 00 00       	mov    edx,0x1
  5aaca0:	be 04 00 00 00       	mov    esi,0x4
  5aaca5:	48 89 c7             	mov    rdi,rax
  5aaca8:	e8 eb e6 ff ff       	call   5a9398
  5aacad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacb1:	ba 00 00 00 00       	mov    edx,0x0
  5aacb6:	be 08 00 00 00       	mov    esi,0x8
  5aacbb:	48 89 c7             	mov    rdi,rax
  5aacbe:	e8 d5 e6 ff ff       	call   5a9398
  5aacc3:	eb 2e                	jmp    5aacf3
  5aacc5:	48 8b 05 fc 37 8e 01 	mov    rax,QWORD PTR [rip+0x18e37fc]        # 1e8e4c8
  5aaccc:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aaccf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacd3:	8b 80 bc 13 00 00    	mov    eax,DWORD PTR [rax+0x13bc]
  5aacd9:	39 c2                	cmp    edx,eax
  5aacdb:	7e 16                	jle    5aacf3
  5aacdd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aace1:	ba 00 00 00 00       	mov    edx,0x0
  5aace6:	be 00 00 40 00       	mov    esi,0x400000
  5aaceb:	48 89 c7             	mov    rdi,rax
  5aacee:	e8 a5 e6 ff ff       	call   5a9398
  5aacf3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacf7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aacfd:	be c1 00 00 00       	mov    esi,0xc1
  5aad02:	48 89 c7             	mov    rdi,rax
  5aad05:	e8 30 9b f2 ff       	call   4d483a
  5aad0a:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5aad0d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad11:	48 89 c7             	mov    rdi,rax
  5aad14:	e8 0b 60 02 00       	call   5d0d24
  5aad19:	85 c0                	test   eax,eax
  5aad1b:	0f 95 c0             	setne  al
  5aad1e:	84 c0                	test   al,al
  5aad20:	74 26                	je     5aad48
  5aad22:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5aad25:	89 c2                	mov    edx,eax
  5aad27:	80 ce 40             	or     dh,0x40
  5aad2a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad2e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aad34:	b9 00 00 00 00       	mov    ecx,0x0
  5aad39:	be c1 00 00 00       	mov    esi,0xc1
  5aad3e:	48 89 c7             	mov    rdi,rax
  5aad41:	e8 9a fe 05 00       	call   60abe0
  5aad46:	eb 24                	jmp    5aad6c
  5aad48:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5aad4b:	89 c2                	mov    edx,eax
  5aad4d:	80 e6 bf             	and    dh,0xbf
  5aad50:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad54:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aad5a:	b9 00 00 00 00       	mov    ecx,0x0
  5aad5f:	be c1 00 00 00       	mov    esi,0xc1
  5aad64:	48 89 c7             	mov    rdi,rax
  5aad67:	e8 74 fe 05 00       	call   60abe0
  5aad6c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad70:	8b 80 20 19 00 00    	mov    eax,DWORD PTR [rax+0x1920]
  5aad76:	85 c0                	test   eax,eax
  5aad78:	7e 0c                	jle    5aad86
  5aad7a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad7e:	48 89 c7             	mov    rdi,rax
  5aad81:	e8 ea 36 02 00       	call   5ce470
  5aad86:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad8a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aad90:	83 f8 07             	cmp    eax,0x7
  5aad93:	0f 85 22 01 00 00    	jne    5aaebb
  5aad99:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad9d:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  5aada3:	85 c0                	test   eax,eax
  5aada5:	0f 8e 10 01 00 00    	jle    5aaebb
  5aadab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadaf:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5aadb5:	85 c0                	test   eax,eax
  5aadb7:	0f 8e fe 00 00 00    	jle    5aaebb
  5aadbd:	e8 73 ca 02 00       	call   5d7835
  5aadc2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5aadc5:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5aadc9:	0f 8e ec 00 00 00    	jle    5aaebb
  5aadcf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadd3:	8b 80 e0 18 00 00    	mov    eax,DWORD PTR [rax+0x18e0]
  5aadd9:	8d 50 01             	lea    edx,[rax+0x1]
  5aaddc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aade0:	89 90 e0 18 00 00    	mov    DWORD PTR [rax+0x18e0],edx
  5aade6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadea:	8b 80 e0 18 00 00    	mov    eax,DWORD PTR [rax+0x18e0]
  5aadf0:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  5aadf3:	0f 8c c2 00 00 00    	jl     5aaebb
  5aadf9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadfd:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5aae03:	48 8b 05 be 36 8e 01 	mov    rax,QWORD PTR [rip+0x18e36be]        # 1e8e4c8
  5aae0a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aae11:	89 d6                	mov    esi,edx
  5aae13:	48 89 c7             	mov    rdi,rax
  5aae16:	e8 13 06 f1 ff       	call   4bb42e
  5aae1b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5aae1f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5aae24:	74 31                	je     5aae57
  5aae26:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae2a:	48 89 c7             	mov    rdi,rax
  5aae2d:	e8 98 f0 f0 ff       	call   4b9eca
  5aae32:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aae36:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5aae3c:	39 d0                	cmp    eax,edx
  5aae3e:	75 17                	jne    5aae57
  5aae40:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae44:	48 89 c7             	mov    rdi,rax
  5aae47:	e8 a2 f0 f0 ff       	call   4b9eee
  5aae4c:	85 c0                	test   eax,eax
  5aae4e:	74 07                	je     5aae57
  5aae50:	b8 01 00 00 00       	mov    eax,0x1
  5aae55:	eb 05                	jmp    5aae5c
  5aae57:	b8 00 00 00 00       	mov    eax,0x0
  5aae5c:	84 c0                	test   al,al
  5aae5e:	74 2f                	je     5aae8f
  5aae60:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae64:	48 89 c7             	mov    rdi,rax
  5aae67:	e8 28 4d 05 00       	call   5ffb94
  5aae6c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5aae70:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5aae75:	74 18                	je     5aae8f
  5aae77:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aae7b:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aae81:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5aae85:	89 d6                	mov    esi,edx
  5aae87:	48 89 c7             	mov    rdi,rax
  5aae8a:	e8 1d 49 58 00       	call   b2f7ac
  5aae8f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aae93:	c7 80 e0 18 00 00 00 	mov    DWORD PTR [rax+0x18e0],0x0
  5aae9a:	00 00 00 
  5aae9d:	eb 1c                	jmp    5aaebb
  5aae9f:	90                   	nop
  5aaea0:	eb 19                	jmp    5aaebb
  5aaea2:	90                   	nop
  5aaea3:	eb 16                	jmp    5aaebb
  5aaea5:	90                   	nop
  5aaea6:	eb 13                	jmp    5aaebb
  5aaea8:	90                   	nop
  5aaea9:	eb 10                	jmp    5aaebb
  5aaeab:	90                   	nop
  5aaeac:	eb 0d                	jmp    5aaebb
  5aaeae:	90                   	nop
  5aaeaf:	eb 0a                	jmp    5aaebb
  5aaeb1:	90                   	nop
  5aaeb2:	eb 07                	jmp    5aaebb
  5aaeb4:	90                   	nop
  5aaeb5:	eb 04                	jmp    5aaebb
  5aaeb7:	90                   	nop
  5aaeb8:	eb 01                	jmp    5aaebb
  5aaeba:	90                   	nop
  5aaebb:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5aaec2:	5b                   	pop    rbx
  5aaec3:	c9                   	leave
  5aaec4:	c3                   	ret
