  5cf79c:	55                   	push   rbp
  5cf79d:	48 89 e5             	mov    rbp,rsp
  5cf7a0:	41 55                	push   r13
  5cf7a2:	41 54                	push   r12
  5cf7a4:	53                   	push   rbx
  5cf7a5:	48 83 ec 38          	sub    rsp,0x38
  5cf7a9:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5cf7ad:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  5cf7b1:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  5cf7b5:	48 8d 05 6c 1f eb 01 	lea    rax,[rip+0x1eb1f6c]        # 2481728
  5cf7bc:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5cf7bf:	84 c0                	test   al,al
  5cf7c1:	75 64                	jne    5cf827
  5cf7c3:	48 8d 3d 5e 1f eb 01 	lea    rdi,[rip+0x1eb1f5e]        # 2481728
  5cf7ca:	e8 29 bb e7 ff       	call   44b2f8
  5cf7cf:	85 c0                	test   eax,eax
  5cf7d1:	0f 95 c0             	setne  al
  5cf7d4:	84 c0                	test   al,al
  5cf7d6:	74 4f                	je     5cf827
  5cf7d8:	bb 00 00 00 00       	mov    ebx,0x0
  5cf7dd:	e8 46 8e 75 00       	call   d28628
  5cf7e2:	be 00 00 00 00       	mov    esi,0x0
  5cf7e7:	48 89 c7             	mov    rdi,rax
  5cf7ea:	e8 55 96 75 00       	call   d28e44
  5cf7ef:	89 05 cf 1f eb 01    	mov    DWORD PTR [rip+0x1eb1fcf],eax        # 24817c4
  5cf7f5:	48 8d 3d 2c 1f eb 01 	lea    rdi,[rip+0x1eb1f2c]        # 2481728
  5cf7fc:	e8 47 be e7 ff       	call   44b648
  5cf801:	eb 24                	jmp    5cf827
  5cf803:	41 89 d4             	mov    r12d,edx
  5cf806:	49 89 c5             	mov    r13,rax
  5cf809:	84 db                	test   bl,bl
  5cf80b:	75 0c                	jne    5cf819
  5cf80d:	48 8d 3d 14 1f eb 01 	lea    rdi,[rip+0x1eb1f14]        # 2481728
  5cf814:	e8 ff bb e7 ff       	call   44b418
  5cf819:	4c 89 e8             	mov    rax,r13
  5cf81c:	49 63 d4             	movsxd rdx,r12d
  5cf81f:	48 89 c7             	mov    rdi,rax
  5cf822:	e8 01 c0 e7 ff       	call   44b828
  5cf827:	48 8d 05 02 1f eb 01 	lea    rax,[rip+0x1eb1f02]        # 2481730
  5cf82e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5cf831:	84 c0                	test   al,al
  5cf833:	75 64                	jne    5cf899
  5cf835:	48 8d 3d f4 1e eb 01 	lea    rdi,[rip+0x1eb1ef4]        # 2481730
  5cf83c:	e8 b7 ba e7 ff       	call   44b2f8
  5cf841:	85 c0                	test   eax,eax
  5cf843:	0f 95 c0             	setne  al
  5cf846:	84 c0                	test   al,al
  5cf848:	74 4f                	je     5cf899
  5cf84a:	bb 00 00 00 00       	mov    ebx,0x0
  5cf84f:	e8 d4 8d 75 00       	call   d28628
  5cf854:	be 01 00 00 00       	mov    esi,0x1
  5cf859:	48 89 c7             	mov    rdi,rax
  5cf85c:	e8 e3 95 75 00       	call   d28e44
  5cf861:	89 05 61 1f eb 01    	mov    DWORD PTR [rip+0x1eb1f61],eax        # 24817c8
  5cf867:	48 8d 3d c2 1e eb 01 	lea    rdi,[rip+0x1eb1ec2]        # 2481730
  5cf86e:	e8 d5 bd e7 ff       	call   44b648
  5cf873:	eb 24                	jmp    5cf899
  5cf875:	41 89 d4             	mov    r12d,edx
  5cf878:	49 89 c5             	mov    r13,rax
  5cf87b:	84 db                	test   bl,bl
  5cf87d:	75 0c                	jne    5cf88b
  5cf87f:	48 8d 3d aa 1e eb 01 	lea    rdi,[rip+0x1eb1eaa]        # 2481730
  5cf886:	e8 8d bb e7 ff       	call   44b418
  5cf88b:	4c 89 e8             	mov    rax,r13
  5cf88e:	49 63 d4             	movsxd rdx,r12d
  5cf891:	48 89 c7             	mov    rdi,rax
  5cf894:	e8 8f bf e7 ff       	call   44b828
  5cf899:	48 8d 05 98 1e eb 01 	lea    rax,[rip+0x1eb1e98]        # 2481738
  5cf8a0:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5cf8a3:	84 c0                	test   al,al
  5cf8a5:	75 64                	jne    5cf90b
  5cf8a7:	48 8d 3d 8a 1e eb 01 	lea    rdi,[rip+0x1eb1e8a]        # 2481738
  5cf8ae:	e8 45 ba e7 ff       	call   44b2f8
  5cf8b3:	85 c0                	test   eax,eax
  5cf8b5:	0f 95 c0             	setne  al
  5cf8b8:	84 c0                	test   al,al
  5cf8ba:	74 4f                	je     5cf90b
  5cf8bc:	bb 00 00 00 00       	mov    ebx,0x0
  5cf8c1:	e8 62 8d 75 00       	call   d28628
  5cf8c6:	be 02 00 00 00       	mov    esi,0x2
  5cf8cb:	48 89 c7             	mov    rdi,rax
  5cf8ce:	e8 71 95 75 00       	call   d28e44
  5cf8d3:	89 05 f3 1e eb 01    	mov    DWORD PTR [rip+0x1eb1ef3],eax        # 24817cc
  5cf8d9:	48 8d 3d 58 1e eb 01 	lea    rdi,[rip+0x1eb1e58]        # 2481738
  5cf8e0:	e8 63 bd e7 ff       	call   44b648
  5cf8e5:	eb 24                	jmp    5cf90b
  5cf8e7:	41 89 d4             	mov    r12d,edx
  5cf8ea:	49 89 c5             	mov    r13,rax
  5cf8ed:	84 db                	test   bl,bl
  5cf8ef:	75 0c                	jne    5cf8fd
  5cf8f1:	48 8d 3d 40 1e eb 01 	lea    rdi,[rip+0x1eb1e40]        # 2481738
  5cf8f8:	e8 1b bb e7 ff       	call   44b418
  5cf8fd:	4c 89 e8             	mov    rax,r13
  5cf900:	49 63 d4             	movsxd rdx,r12d
  5cf903:	48 89 c7             	mov    rdi,rax
  5cf906:	e8 1d bf e7 ff       	call   44b828
  5cf90b:	8b 05 b3 1e eb 01    	mov    eax,DWORD PTR [rip+0x1eb1eb3]        # 24817c4
  5cf911:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5cf914:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5cf919:	0f 84 90 00 00 00    	je     5cf9af
  5cf91f:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5cf924:	0f 84 85 00 00 00    	je     5cf9af
  5cf92a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5cf92e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cf934:	be cc 01 00 00       	mov    esi,0x1cc
  5cf939:	48 89 c7             	mov    rdi,rax
  5cf93c:	e8 f9 4e f0 ff       	call   4d483a
  5cf941:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  5cf944:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5cf948:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cf94e:	be ca 01 00 00       	mov    esi,0x1ca
  5cf953:	48 89 c7             	mov    rdi,rax
  5cf956:	e8 df 4e f0 ff       	call   4d483a
  5cf95b:	89 c3                	mov    ebx,eax
  5cf95d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5cf961:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cf967:	be cb 01 00 00       	mov    esi,0x1cb
  5cf96c:	48 89 c7             	mov    rdi,rax
  5cf96f:	e8 c6 4e f0 ff       	call   4d483a
  5cf974:	89 da                	mov    edx,ebx
  5cf976:	29 c2                	sub    edx,eax
  5cf978:	89 d0                	mov    eax,edx
  5cf97a:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  5cf97d:	8b 05 45 1e eb 01    	mov    eax,DWORD PTR [rip+0x1eb1e45]        # 24817c8
  5cf983:	39 45 dc             	cmp    DWORD PTR [rbp-0x24],eax
  5cf986:	7e 05                	jle    5cf98d
  5cf988:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5cf98b:	eb 06                	jmp    5cf993
  5cf98d:	8b 05 35 1e eb 01    	mov    eax,DWORD PTR [rip+0x1eb1e35]        # 24817c8
  5cf993:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5cf996:	8b 05 30 1e eb 01    	mov    eax,DWORD PTR [rip+0x1eb1e30]        # 24817cc
  5cf99c:	39 45 dc             	cmp    DWORD PTR [rbp-0x24],eax
  5cf99f:	7d 05                	jge    5cf9a6
  5cf9a1:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5cf9a4:	eb 06                	jmp    5cf9ac
  5cf9a6:	8b 05 20 1e eb 01    	mov    eax,DWORD PTR [rip+0x1eb1e20]        # 24817cc
  5cf9ac:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5cf9af:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5cf9b2:	48 83 c4 38          	add    rsp,0x38
  5cf9b6:	5b                   	pop    rbx
  5cf9b7:	41 5c                	pop    r12
  5cf9b9:	41 5d                	pop    r13
  5cf9bb:	c9                   	leave
  5cf9bc:	c3                   	ret
