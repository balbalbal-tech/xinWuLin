
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005cf9be <.data+0x1cf9be>:
  5cf9be:	55                   	push   rbp
  5cf9bf:	48 89 e5             	mov    rbp,rsp
  5cf9c2:	41 55                	push   r13
  5cf9c4:	41 54                	push   r12
  5cf9c6:	53                   	push   rbx
  5cf9c7:	48 83 ec 38          	sub    rsp,0x38
  5cf9cb:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5cf9cf:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  5cf9d3:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  5cf9d7:	48 8d 05 62 1d eb 01 	lea    rax,[rip+0x1eb1d62]        # 0x2481740
  5cf9de:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5cf9e1:	84 c0                	test   al,al
  5cf9e3:	75 64                	jne    0x5cfa49
  5cf9e5:	48 8d 3d 54 1d eb 01 	lea    rdi,[rip+0x1eb1d54]        # 0x2481740
  5cf9ec:	e8 07 b9 e7 ff       	call   0x44b2f8
  5cf9f1:	85 c0                	test   eax,eax
  5cf9f3:	0f 95 c0             	setne  al
  5cf9f6:	84 c0                	test   al,al
  5cf9f8:	74 4f                	je     0x5cfa49
  5cf9fa:	bb 00 00 00 00       	mov    ebx,0x0
  5cf9ff:	e8 24 8c 75 00       	call   0xd28628
  5cfa04:	be 03 00 00 00       	mov    esi,0x3
  5cfa09:	48 89 c7             	mov    rdi,rax
  5cfa0c:	e8 33 94 75 00       	call   0xd28e44
  5cfa11:	89 05 a1 1d eb 01    	mov    DWORD PTR [rip+0x1eb1da1],eax        # 0x24817b8
  5cfa17:	48 8d 3d 22 1d eb 01 	lea    rdi,[rip+0x1eb1d22]        # 0x2481740
  5cfa1e:	e8 25 bc e7 ff       	call   0x44b648
  5cfa23:	eb 24                	jmp    0x5cfa49
  5cfa25:	41 89 d4             	mov    r12d,edx
  5cfa28:	49 89 c5             	mov    r13,rax
  5cfa2b:	84 db                	test   bl,bl
  5cfa2d:	75 0c                	jne    0x5cfa3b
  5cfa2f:	48 8d 3d 0a 1d eb 01 	lea    rdi,[rip+0x1eb1d0a]        # 0x2481740
  5cfa36:	e8 dd b9 e7 ff       	call   0x44b418
  5cfa3b:	4c 89 e8             	mov    rax,r13
  5cfa3e:	49 63 d4             	movsxd rdx,r12d
  5cfa41:	48 89 c7             	mov    rdi,rax
  5cfa44:	e8 df bd e7 ff       	call   0x44b828
  5cfa49:	48 8d 05 f8 1c eb 01 	lea    rax,[rip+0x1eb1cf8]        # 0x2481748
  5cfa50:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5cfa53:	84 c0                	test   al,al
  5cfa55:	75 64                	jne    0x5cfabb
  5cfa57:	48 8d 3d ea 1c eb 01 	lea    rdi,[rip+0x1eb1cea]        # 0x2481748
  5cfa5e:	e8 95 b8 e7 ff       	call   0x44b2f8
  5cfa63:	85 c0                	test   eax,eax
  5cfa65:	0f 95 c0             	setne  al
  5cfa68:	84 c0                	test   al,al
  5cfa6a:	74 4f                	je     0x5cfabb
  5cfa6c:	bb 00 00 00 00       	mov    ebx,0x0
  5cfa71:	e8 b2 8b 75 00       	call   0xd28628
  5cfa76:	be 04 00 00 00       	mov    esi,0x4
  5cfa7b:	48 89 c7             	mov    rdi,rax
  5cfa7e:	e8 c1 93 75 00       	call   0xd28e44
  5cfa83:	89 05 33 1d eb 01    	mov    DWORD PTR [rip+0x1eb1d33],eax        # 0x24817bc
  5cfa89:	48 8d 3d b8 1c eb 01 	lea    rdi,[rip+0x1eb1cb8]        # 0x2481748
  5cfa90:	e8 b3 bb e7 ff       	call   0x44b648
  5cfa95:	eb 24                	jmp    0x5cfabb
  5cfa97:	41 89 d4             	mov    r12d,edx
  5cfa9a:	49 89 c5             	mov    r13,rax
  5cfa9d:	84 db                	test   bl,bl
  5cfa9f:	75 0c                	jne    0x5cfaad
  5cfaa1:	48 8d 3d a0 1c eb 01 	lea    rdi,[rip+0x1eb1ca0]        # 0x2481748
  5cfaa8:	e8 6b b9 e7 ff       	call   0x44b418
  5cfaad:	4c 89 e8             	mov    rax,r13
  5cfab0:	49 63 d4             	movsxd rdx,r12d
  5cfab3:	48 89 c7             	mov    rdi,rax
  5cfab6:	e8 6d bd e7 ff       	call   0x44b828
  5cfabb:	48 8d 05 8e 1c eb 01 	lea    rax,[rip+0x1eb1c8e]        # 0x2481750
  5cfac2:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5cfac5:	84 c0                	test   al,al
  5cfac7:	75 64                	jne    0x5cfb2d
  5cfac9:	48 8d 3d 80 1c eb 01 	lea    rdi,[rip+0x1eb1c80]        # 0x2481750
  5cfad0:	e8 23 b8 e7 ff       	call   0x44b2f8
  5cfad5:	85 c0                	test   eax,eax
  5cfad7:	0f 95 c0             	setne  al
  5cfada:	84 c0                	test   al,al
  5cfadc:	74 4f                	je     0x5cfb2d
  5cfade:	bb 00 00 00 00       	mov    ebx,0x0
  5cfae3:	e8 40 8b 75 00       	call   0xd28628
  5cfae8:	be 05 00 00 00       	mov    esi,0x5
  5cfaed:	48 89 c7             	mov    rdi,rax
  5cfaf0:	e8 4f 93 75 00       	call   0xd28e44
  5cfaf5:	89 05 c5 1c eb 01    	mov    DWORD PTR [rip+0x1eb1cc5],eax        # 0x24817c0
  5cfafb:	48 8d 3d 4e 1c eb 01 	lea    rdi,[rip+0x1eb1c4e]        # 0x2481750
  5cfb02:	e8 41 bb e7 ff       	call   0x44b648
  5cfb07:	eb 24                	jmp    0x5cfb2d
  5cfb09:	41 89 d4             	mov    r12d,edx
  5cfb0c:	49 89 c5             	mov    r13,rax
  5cfb0f:	84 db                	test   bl,bl
  5cfb11:	75 0c                	jne    0x5cfb1f
  5cfb13:	48 8d 3d 36 1c eb 01 	lea    rdi,[rip+0x1eb1c36]        # 0x2481750
  5cfb1a:	e8 f9 b8 e7 ff       	call   0x44b418
  5cfb1f:	4c 89 e8             	mov    rax,r13
  5cfb22:	49 63 d4             	movsxd rdx,r12d
  5cfb25:	48 89 c7             	mov    rdi,rax
  5cfb28:	e8 fb bc e7 ff       	call   0x44b828
  5cfb2d:	8b 05 85 1c eb 01    	mov    eax,DWORD PTR [rip+0x1eb1c85]        # 0x24817b8
  5cfb33:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5cfb36:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5cfb3b:	0f 84 90 00 00 00    	je     0x5cfbd1
  5cfb41:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5cfb46:	0f 84 85 00 00 00    	je     0x5cfbd1
  5cfb4c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5cfb50:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cfb56:	be cf 01 00 00       	mov    esi,0x1cf
  5cfb5b:	48 89 c7             	mov    rdi,rax
  5cfb5e:	e8 d7 4c f0 ff       	call   0x4d483a
  5cfb63:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  5cfb66:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5cfb6a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cfb70:	be cd 01 00 00       	mov    esi,0x1cd
  5cfb75:	48 89 c7             	mov    rdi,rax
  5cfb78:	e8 bd 4c f0 ff       	call   0x4d483a
  5cfb7d:	89 c3                	mov    ebx,eax
  5cfb7f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5cfb83:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cfb89:	be ce 01 00 00       	mov    esi,0x1ce
  5cfb8e:	48 89 c7             	mov    rdi,rax
  5cfb91:	e8 a4 4c f0 ff       	call   0x4d483a
  5cfb96:	89 da                	mov    edx,ebx
  5cfb98:	29 c2                	sub    edx,eax
  5cfb9a:	89 d0                	mov    eax,edx
  5cfb9c:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  5cfb9f:	8b 05 17 1c eb 01    	mov    eax,DWORD PTR [rip+0x1eb1c17]        # 0x24817bc
  5cfba5:	39 45 dc             	cmp    DWORD PTR [rbp-0x24],eax
  5cfba8:	7e 05                	jle    0x5cfbaf
  5cfbaa:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5cfbad:	eb 06                	jmp    0x5cfbb5
  5cfbaf:	8b 05 07 1c eb 01    	mov    eax,DWORD PTR [rip+0x1eb1c07]        # 0x24817bc
  5cfbb5:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5cfbb8:	8b 05 02 1c eb 01    	mov    eax,DWORD PTR [rip+0x1eb1c02]        # 0x24817c0
  5cfbbe:	39 45 dc             	cmp    DWORD PTR [rbp-0x24],eax
  5cfbc1:	7d 05                	jge    0x5cfbc8
  5cfbc3:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5cfbc6:	eb 06                	jmp    0x5cfbce
  5cfbc8:	8b 05 f2 1b eb 01    	mov    eax,DWORD PTR [rip+0x1eb1bf2]        # 0x24817c0
  5cfbce:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5cfbd1:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5cfbd4:	48 83 c4 38          	add    rsp,0x38
  5cfbd8:	5b                   	pop    rbx
  5cfbd9:	41 5c                	pop    r12
  5cfbdb:	41 5d                	pop    r13
  5cfbdd:	c9                   	leave
  5cfbde:	c3                   	ret
