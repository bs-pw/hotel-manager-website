#!/bin/bash
# run-tests.sh

# Build and start the testing containers
docker-compose build backend-tests
docker-compose run --rm backend-tests

# Return the exit code from the test container
exit $?